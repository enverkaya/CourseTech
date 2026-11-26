using CourseTech.Data;
using CourseTech.Models.Dashboard;
using CourseTech.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Services
{
    public class DashboardService : IDashboardService
    {
        // Son kayıtlar ve aktiviteler için gösterilecek kayıt sayıları.
        private const int RecentItemCount = 5;
        private const int ActivityItemCount = 6;

        private readonly ApplicationDbContext _context;

        // Veritabanı bağlantısını servis içerisine aktarır.
        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kullanıcının yetkilerine ve eğitim dönemine göre
        // Dashboard bilgilerini hazırlar.
        public async Task<DashboardViewModel> GetDashboardAsync(
            bool canViewTeachers,
            bool canViewAdminContent,
            int? academicPeriodId = null,
            CancellationToken cancellationToken = default)
        {
            // Seçilen dönemi, seçim yoksa aktif dönemi tek sorguda getirir.
            var periodQuery = _context.AcademicPeriods.AsNoTracking();
            var academicPeriod = academicPeriodId is int selectedId
                ? await periodQuery.SingleOrDefaultAsync(period => period.Id == selectedId, cancellationToken)
                : await periodQuery.SingleOrDefaultAsync(period => period.IsActive, cancellationToken);

            // Geçersiz dönem seçilmişse dönem bilgisini temizler.
            academicPeriodId = academicPeriod?.Id;

            // Öğrencileri seçilen eğitim dönemine göre filtreler.
            // Eğitim dönemi bulunmuyorsa boş sonuç döndürür.
            var studentQuery = _context.Students
                .AsNoTracking()
                .Where(student =>
                    academicPeriodId.HasValue &&
                    student.AcademicPeriodId == academicPeriodId);

            // Sınıfları seçilen eğitim dönemine göre filtreler.
            var classroomQuery = _context.Classrooms
                .AsNoTracking()
                .Where(classroom =>
                    academicPeriodId.HasValue &&
                    classroom.AcademicPeriodId == academicPeriodId);

            // Ödeme planlarını eğitim dönemine göre filtreler.
            // Silinmiş öğrencilere ait ödeme planları da dahil edilir.
            var paymentPlanQuery = _context.StudentPaymentPlans
                .AsNoTracking()
                .Where(plan =>
                    academicPeriodId.HasValue &&
                    plan.AcademicPeriodId == academicPeriodId);

            // Seçilen döneme ait geçerli tahsilatları getirir.
            // İptal edilmiş tahsilatlar hesaplamaya dahil edilmez.
            var paymentQuery = _context.Payments
                .AsNoTracking()
                .Where(payment =>
                    academicPeriodId.HasValue &&
                    payment.AcademicPeriodId == academicPeriodId &&
                    !payment.IsCancelled);

            // Öğretmenler eğitim döneminden bağımsızdır.
            // Öğretmen istatistikleri yalnızca yetkili kullanıcılar
            // için hesaplanır.
            var totalTeacherCount = 0;
            var activeTeacherCount = 0;

            if (canViewTeachers)
            {
                var teacherStatistics = await _context.Teachers
                    .AsNoTracking()
                    .GroupBy(_ => 1)
                    .Select(group => new
                    {
                        Total = group.Count(),
                        Active = group.Count(teacher => teacher.IsActive)
                    })
                    .SingleOrDefaultAsync(cancellationToken);

                totalTeacherCount = teacherStatistics?.Total ?? 0;
                activeTeacherCount = teacherStatistics?.Active ?? 0;
            }

            // Eğitim dönemine ait toplam ödeme planı tutarını hesaplar.
            var totalPaymentPlanAmount = await paymentPlanQuery
                .SumAsync(
                    plan => (decimal?)plan.TotalAmount,
                    cancellationToken) ?? 0m;

            // Eğitim dönemine ait geçerli tahsilatların toplamını hesaplar.
            var totalPaidAmount = await paymentQuery
                .SumAsync(
                    payment => (decimal?)payment.Amount,
                    cancellationToken) ?? 0m;

            // Her ödeme planının kalan borcunu ayrı ayrı hesaplar.
            // Fazla ödeme bulunan bir planın tutarı başka bir
            // öğrencinin borcunu azaltmaz.
            var totalRemainingAmount = await paymentPlanQuery
                .Select(plan => new
                {
                    plan.TotalAmount,

                    PaidAmount = plan.Payments
                        .Where(payment => !payment.IsCancelled)
                        .Sum(payment => (decimal?)payment.Amount) ?? 0m
                })
                .SumAsync(
                    plan => (decimal?)(
                        plan.TotalAmount > plan.PaidAmount
                            ? plan.TotalAmount - plan.PaidAmount
                            : 0m),
                    cancellationToken) ?? 0m;

            // Dashboard üzerinde gösterilecek temel bilgileri hazırlar.
            var model = new DashboardViewModel
            {
                // Eğitim dönemi bilgileri.
                AcademicPeriodId = academicPeriodId,

                AcademicPeriodName =
                    academicPeriod?.Name ?? "Eğitim dönemi seçilmemiş",

                IsAcademicPeriodActive =
                    academicPeriod?.IsActive ?? false,

                // Seçilen döneme ait öğrenci sayısı.
                TotalStudentCount = await studentQuery
                    .CountAsync(cancellationToken),

                // Öğretmen istatistikleri tüm dönemlerden bağımsızdır.
                TotalTeacherCount = totalTeacherCount,

                ActiveTeacherCount = activeTeacherCount,

                InactiveTeacherCount =
                    totalTeacherCount - activeTeacherCount,

                // Eğitim programları dönemden bağımsızdır.
                TotalEducationProgramCount =
                    await _context.EducationPrograms
                        .AsNoTracking()
                        .CountAsync(cancellationToken),

                // Seçilen döneme ait sınıf sayısı.
                TotalClassroomCount = await classroomQuery
                    .CountAsync(cancellationToken),

                // Seçilen döneme ait finansal bilgiler.
                TotalPaymentPlanAmount = totalPaymentPlanAmount,

                TotalPaidAmount = totalPaidAmount,

                TotalRemainingAmount = totalRemainingAmount,

                // Kullanıcının görüntüleme yetkileri.
                CanViewTeachers = canViewTeachers,

                CanViewAdminContent = canViewAdminContent
            };

            // Seçilen dönemde en son kayıt edilen öğrencileri getirir.
            model.RecentStudents = await studentQuery
                .OrderByDescending(student => student.RegistrationDate)
                .ThenByDescending(student => student.Id)
                .Take(RecentItemCount)
                .Select(student => new DashboardStudentViewModel
                {
                    Id = student.Id,

                    FullName =
                        student.FirstName + " " + student.LastName,

                    EducationType = student.EducationType,

                    // Öğrencinin sınıfı silinmiş veya kaldırılmış olabilir.
                    ClassroomName = student.Classroom != null
                        ? student.Classroom.Name
                        : "Sınıf Atanmamış",

                    RegistrationDate = student.RegistrationDate
                })
                .ToListAsync(cancellationToken);

            // Seçilen eğitim dönemindeki öğrencilerin
            // eğitim türlerine göre dağılımını hesaplar.
            model.EducationDistribution = await studentQuery
                .Where(student => student.EducationType != string.Empty)
                .GroupBy(student => student.EducationType)
                .Select(group => new DashboardEducationDistributionViewModel
                {
                    EducationType = group.Key,
                    StudentCount = group.Count()
                })
                .OrderByDescending(item => item.StudentCount)
                .ThenBy(item => item.EducationType)
                .ToListAsync(cancellationToken);

            // Öğretmen bilgilerini yalnızca Admin ve Manager görebilir.
            if (canViewTeachers)
            {
                // Öğretmenler eğitim döneminden bağımsız listelenir.
                model.RecentTeachers = await _context.Teachers
                    .AsNoTracking()
                    .OrderByDescending(teacher => teacher.Id)
                    .Take(RecentItemCount)
                    .Select(teacher => new DashboardTeacherViewModel
                    {
                        Id = teacher.Id,
                        FullName = teacher.FullName,
                        Branch = teacher.Branch,
                        IsActive = teacher.IsActive
                    })
                    .ToListAsync(cancellationToken);
            }

            // Yönetim ve web sitesi bilgilerini yalnızca Admin görebilir.
            if (canViewAdminContent)
            {
                // İletişim mesajları eğitim döneminden bağımsızdır.
                model.UnreadMessageCount = await _context.ContactMessages
                    .AsNoTracking()
                    .CountAsync(
                        message => !message.IsRead,
                        cancellationToken);

                // En son gönderilen iletişim mesajlarını getirir.
                model.RecentMessages = await _context.ContactMessages
                    .AsNoTracking()
                    .OrderByDescending(message => message.CreatedDate)
                    .ThenByDescending(message => message.Id)
                    .Take(RecentItemCount)
                    .Select(message => new DashboardContactMessageViewModel
                    {
                        Id = message.Id,
                        FullName = message.FullName,
                        Subject = message.Subject,
                        CreatedDate = message.CreatedDate,
                        IsRead = message.IsRead
                    })
                    .ToListAsync(cancellationToken);

                // Seçilen dönemdeki öğrenci sayılarını eğitim
                // türlerine göre sözlük içerisinde saklar.
                var studentCountsByEducationType =
                    model.EducationDistribution
                        .GroupBy(
                            item => item.EducationType.Trim(),
                            StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Sum(item => item.StudentCount),
                            StringComparer.OrdinalIgnoreCase);

                // Eğitim programlarını gösterim sırasına göre getirir.
                var educationPrograms = await _context.EducationPrograms
                    .AsNoTracking()
                    .OrderBy(program => program.DisplayOrder)
                    .ThenBy(program => program.Id)
                    .Select(program => new DashboardEducationProgramViewModel
                    {
                        Id = program.Id,
                        Name = program.Name,
                        DisplayOrder = program.DisplayOrder
                    })
                    .ToListAsync(cancellationToken);

                // Her eğitim programına seçilen dönemdeki
                // öğrenci sayısını aktarır.
                foreach (var program in educationPrograms)
                {
                    studentCountsByEducationType.TryGetValue(
                        program.Name.Trim(),
                        out var studentCount);

                    program.StudentCount = studentCount;
                }

                model.EducationPrograms = educationPrograms;
            }

            // Dashboard üzerinde gösterilecek son aktiviteleri hazırlar.
            model.RecentActivities = await GetRecentActivitiesAsync(
                model.RecentStudents,
                model.RecentMessages,
                academicPeriodId,
                cancellationToken);

            return model;
        }

        // Öğrenci kayıtlarını, iletişim mesajlarını ve tahsilatları
        // tarih sırasına göre birleştirerek son aktiviteleri oluşturur.
        private async Task<List<DashboardActivityViewModel>>
            GetRecentActivitiesAsync(
                IEnumerable<DashboardStudentViewModel> students,
                IEnumerable<DashboardContactMessageViewModel> messages,
                int? academicPeriodId,
                CancellationToken cancellationToken)
        {
            // Son öğrenci kayıtlarını aktivite listesine ekler.
            var activities = students
                .Select(student => new DashboardActivityViewModel
                {
                    ActivityType = "Student",

                    Title = "Yeni öğrenci kaydı",

                    Description =
                        $"{student.FullName} · {student.ClassroomName}",

                    OccurredAt = student.RegistrationDate
                })
                .ToList();

            // Yetkili kullanıcıya gönderilen iletişim mesajlarını ekler.
            activities.AddRange(
                messages.Select(message => new DashboardActivityViewModel
                {
                    ActivityType = "Message",

                    Title = "Yeni iletişim mesajı",

                    Description =
                        $"{message.FullName} · {message.Subject}",

                    OccurredAt = message.CreatedDate
                }));

            // Seçilen eğitim dönemindeki son geçerli tahsilatları getirir.
            var payments = await _context.Payments
                .AsNoTracking()
                .Where(payment =>
                    academicPeriodId.HasValue &&
                    payment.AcademicPeriodId == academicPeriodId &&
                    !payment.IsCancelled)
                .OrderByDescending(payment => payment.PaymentDate)
                .ThenByDescending(payment => payment.Id)
                .Take(RecentItemCount)
                .Select(payment => new
                {
                    payment.Amount,
                    payment.PaymentMethod,
                    payment.PaymentDate,

                    // Öğrenci silinse bile tahsilat sırasında saklanan
                    // öğrenci adı ve soyadı kullanılmaya devam edilir.
                    StudentFullName =
                        payment.StudentFirstName + " " +
                        payment.StudentLastName
                })
                .ToListAsync(cancellationToken);

            // Son tahsilatları aktivite listesine ekler.
            activities.AddRange(
                payments.Select(payment => new DashboardActivityViewModel
                {
                    ActivityType = "Payment",

                    Title = "Tahsilat alındı",

                    Description =
                        $"{payment.StudentFullName} · " +
                        $"{payment.Amount:N0} TL · " +
                        $"{payment.PaymentMethod}",

                    OccurredAt = payment.PaymentDate
                }));

            // Aktiviteleri en yeniden en eskiye doğru sıralar
            // ve belirlenen kayıt sayısı kadar sonuç döndürür.
            return activities
                .OrderByDescending(activity => activity.OccurredAt)
                .Take(ActivityItemCount)
                .ToList();
        }
    }
}
