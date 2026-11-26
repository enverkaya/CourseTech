using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.Student;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CourseTech.Controllers
{
    // Öğrenci yönetimi işlemlerini gerçekleştirir.
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Veritabanı bağlantısını alır.
        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Öğrencileri arayarak sayfalı şekilde listeler.
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            int page = 1,
            int? academicPeriodId = null)
        {
            page = Math.Max(1, page);

            const int pageSize = 10;

            // Dönem seçilmemişse aktif eğitim dönemini getirir.
            if (!academicPeriodId.HasValue)
            {
                academicPeriodId = await _context.AcademicPeriods
                    .Where(p => p.IsActive)
                    .Select(p => (int?)p.Id)
                    .FirstOrDefaultAsync();
            }

            // Öğrenci kayıtlarını eğitim dönemine göre sorgular.
            var query = _context.Students
                .AsNoTracking()
                .Include(s => s.Classroom)
                .Where(s => s.AcademicPeriodId == academicPeriodId)
                .AsQueryable();

            // Öğrenci adı, soyadı, eğitim türü ve sınıfa göre arama yapar.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(s =>
                    s.FirstName.Contains(searchTerm) ||
                    s.LastName.Contains(searchTerm) ||
                    s.EducationType.Contains(searchTerm) ||
                    (s.Classroom != null &&
                     s.Classroom.Name.Contains(searchTerm)));
            }

            // Toplam kayıt sayısını hesaplar.
            var totalCount = await query.CountAsync();

            var totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            page = Math.Min(page, totalPages);

            // İstenen sayfadaki öğrencileri getirir.
            var students = await query
                .OrderBy(s => s.FirstName)
                .ThenBy(s => s.LastName)
                .ThenBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentViewModel
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    PhoneNumber = s.PhoneNumber,
                    EducationType = s.EducationType,
                    ClassroomId = s.ClassroomId,
                    ClassroomName = s.Classroom != null
                        ? s.Classroom.Name
                        : "Sınıf Atanmamış"
                })
                .ToListAsync();

            // Eğitim dönemi seçim listesini hazırlar.
            ViewBag.AcademicPeriods = await _context.AcademicPeriods
                .AsNoTracking()
                .OrderByDescending(p => p.StartDate)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name,
                    Selected = p.Id == academicPeriodId
                })
                .ToListAsync();

            // Seçili eğitim dönemini View tarafına aktarır.
            ViewBag.AcademicPeriodId = academicPeriodId;

            // Liste sayfasının ihtiyaç duyduğu bilgileri hazırlar.
            var model = new StudentListViewModel
            {
                Students = students,
                SearchTerm = searchTerm,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return View(model);
        }

        // Öğrencinin tüm detaylarını getirir.
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            // Öğrenciyi sınıf ve eğitim dönemi bilgileriyle getirir.
            var student = await _context.Students
                .AsNoTracking()
                .Include(s => s.Classroom)
                .Include(s => s.AcademicPeriod)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            // Eğitim dönemi bilgisini View tarafına aktarır.
            ViewBag.AcademicPeriodId = student.AcademicPeriodId;
            ViewBag.AcademicPeriodName = student.AcademicPeriod.Name;

            // Entity bilgilerini detay ViewModel'ine aktarır.
            var model = new StudentDetailsViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                PhoneNumber = student.PhoneNumber,
                BirthDate = student.BirthDate,
                ParentFullName = student.ParentFullName,
                ParentPhoneNumber = student.ParentPhoneNumber,
                ParentRelationship = student.ParentRelationship,
                EducationType = student.EducationType,
                RegistrationDate = student.RegistrationDate,
                ClassroomId = student.ClassroomId,
                ClassroomName = student.Classroom?.Name
                    ?? "Sınıf Atanmamış"
            };

            return View(model);
        }

        // Yeni öğrenci oluşturma sayfasını açar.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Aktif eğitim dönemini getirir.
            var academicPeriod = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IsActive);

            // Aktif eğitim dönemi yoksa öğrenci kaydı oluşturulamaz.
            if (academicPeriod == null)
            {
                TempData["Error"] =
                    "Öğrenci kaydetmeden önce aktif bir eğitim dönemi oluşturunuz.";

                return RedirectToAction(nameof(Index));
            }

            var model = new StudentViewModel();

            ViewBag.AcademicPeriodName = academicPeriod.Name;

            // Yalnızca aktif eğitim dönemindeki sınıfları getirir.
            await LoadClassroomOptionsAsync(
                model,
                academicPeriod.Id);

            return View(model);
        }

        // Yeni öğrenci kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentViewModel model)
        {
            try
            {
                return await CreateInActivePeriodAsync(model);
            }
            catch (Exception exception) when (
                exception is DbUpdateException or SqlException { Number: 1205 })
            {
                TempData["Error"] =
                    "Öğrenci kaydedilemedi. Aktif dönemi kontrol edip tekrar deneyiniz.";

                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<IActionResult> CreateInActivePeriodAsync(StudentViewModel model)
        {
            // Dönem ve sınıf doğrulamasını öğrenci kaydıyla aynı işlemde tutar.
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            // Aktif eğitim dönemini veritabanından getirir.
            var academicPeriod = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IsActive);

            if (academicPeriod == null)
            {
                TempData["Error"] =
                    "Aktif bir eğitim dönemi bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            // Seçilen sınıfın aktif eğitim dönemine ait olduğunu kontrol eder.
            var classroomExists = await _context.Classrooms
                .AnyAsync(c =>
                    c.Id == model.ClassroomId &&
                    c.IsActive &&
                    c.AcademicPeriodId == academicPeriod.Id);

            if (!classroomExists)
            {
                ModelState.AddModelError(
                    nameof(model.ClassroomId),
                    "Lütfen aktif eğitim dönemine ait geçerli bir sınıf seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.AcademicPeriodName = academicPeriod.Name;

                await LoadClassroomOptionsAsync(
                    model,
                    academicPeriod.Id);

                return View(model);
            }

            // ViewModel bilgilerini öğrenci Entity'sine aktarır.
            var student = new Student
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                PhoneNumber = model.PhoneNumber,
                BirthDate = model.BirthDate,
                ParentFullName = model.ParentFullName.Trim(),
                ParentPhoneNumber = model.ParentPhoneNumber.Trim(),
                ParentRelationship = model.ParentRelationship.Trim(),
                EducationType = model.EducationType,
                ClassroomId = model.ClassroomId,
                AcademicPeriodId = academicPeriod.Id,
                RegistrationDate = DateTime.UtcNow
            };

            // Yeni öğrenciyi veritabanına ekler.
            _context.Students.Add(student);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] =
                "Öğrenci başarıyla kaydedildi.";

            return RedirectToAction(nameof(Index), new
            {
                academicPeriodId = academicPeriod.Id
            });
        }

        // Öğrenci düzenleme sayfasını açar.
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            // Düzenlenecek öğrenciyi eğitim dönemiyle birlikte getirir.
            var student = await _context.Students
                .AsNoTracking()
                .Include(s => s.AcademicPeriod)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            // Entity bilgilerini ViewModel'e aktarır.
            var model = new StudentViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                PhoneNumber = student.PhoneNumber,
                BirthDate = student.BirthDate,
                ParentFullName = student.ParentFullName,
                ParentPhoneNumber = student.ParentPhoneNumber,
                ParentRelationship = student.ParentRelationship,
                EducationType = student.EducationType,
                ClassroomId = student.ClassroomId
            };

            ViewBag.AcademicPeriodId = student.AcademicPeriodId;
            ViewBag.AcademicPeriodName = student.AcademicPeriod.Name;

            // Öğrencinin kendi eğitim dönemindeki sınıfları getirir.
            await LoadClassroomOptionsAsync(
                model,
                student.AcademicPeriodId,
                student.ClassroomId);

            return View(model);
        }

        // Öğrenci bilgilerini günceller.
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            StudentViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            // Güncellenecek mevcut öğrenciyi getirir.
            var student = await _context.Students
                .Include(s => s.AcademicPeriod)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            // Sınıf seçilmişse öğrencinin eğitim dönemine ait olduğunu kontrol eder.
            if (model.ClassroomId.HasValue)
            {
                var classroomExists = await _context.Classrooms
                    .AnyAsync(c =>
                        c.Id == model.ClassroomId &&
                        c.AcademicPeriodId == student.AcademicPeriodId &&
                        (c.IsActive || c.Id == student.ClassroomId));

                if (!classroomExists)
                {
                    ModelState.AddModelError(
                        nameof(model.ClassroomId),
                        "Lütfen öğrencinin eğitim dönemine ait geçerli bir sınıf seçiniz.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.AcademicPeriodId = student.AcademicPeriodId;
                ViewBag.AcademicPeriodName =
                    student.AcademicPeriod.Name;

                await LoadClassroomOptionsAsync(
                    model,
                    student.AcademicPeriodId,
                    student.ClassroomId);

                return View(model);
            }

            // Öğrencinin bilgilerini günceller.
            student.FirstName = model.FirstName.Trim();
            student.LastName = model.LastName.Trim();
            student.PhoneNumber = model.PhoneNumber;
            student.BirthDate = model.BirthDate;
            student.ParentFullName = model.ParentFullName.Trim();
            student.ParentPhoneNumber = model.ParentPhoneNumber.Trim();
            student.ParentRelationship = model.ParentRelationship.Trim();
            student.EducationType = model.EducationType;
            student.ClassroomId = model.ClassroomId;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Öğrenci bilgileri güncellendi.";

            return RedirectToAction(nameof(Index), new
            {
                academicPeriodId = student.AcademicPeriodId
            });
        }

        // Öğrenciyi siler ve finansal kayıtlarını korur.
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // Veritabanı işlemlerinin bütünlüğünü sağlar.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                // Silinecek öğrenciyi sınıf bilgisiyle birlikte getirir.
                var student = await _context.Students
                    .Include(s => s.Classroom)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (student == null)
                    return NotFound();

                // Öğrencinin eğitim dönemi bilgisini saklar.
                var academicPeriodId = student.AcademicPeriodId;

                // Öğrenciye ait bütün ödeme planlarını getirir.
                var paymentPlans = await _context.StudentPaymentPlans
                    .Where(p => p.StudentId == id)
                    .ToListAsync();

                // Öğrencinin silinme tarihini belirler.
                var deletedDate = DateTime.UtcNow;

                // Öğrenci bilgilerini ödeme planlarında saklar.
                foreach (var plan in paymentPlans)
                {
                    plan.OriginalStudentId = student.Id;
                    plan.StudentFirstName = student.FirstName;
                    plan.StudentLastName = student.LastName;
                    plan.StudentPhoneNumber = student.PhoneNumber;
                    plan.StudentEducationType = student.EducationType;

                    // Sınıf daha önce silindiyse kayıtlı sınıf adını korur.
                    plan.StudentClassroomName =
                        student.Classroom?.Name
                        ?? plan.StudentClassroomName;

                    plan.ParentFullName = student.ParentFullName;
                    plan.ParentPhoneNumber = student.ParentPhoneNumber;
                    plan.StudentDeletedDate = deletedDate;

                    // Ödeme planının öğrenci bağlantısını kaldırır.
                    plan.StudentId = null;
                    plan.Student = null;
                }

                // Ödeme planlarındaki değişiklikleri kaydeder.
                await _context.SaveChangesAsync();

                // Öğrenciyi veritabanından tamamen siler.
                // Ödeme planları, taksitler ve tahsilatlar korunur.
                _context.Students.Remove(student);

                await _context.SaveChangesAsync();

                // Bütün işlemleri onaylar.
                await transaction.CommitAsync();

                TempData["Success"] = paymentPlans.Count > 0
                    ? "Öğrenci silindi. Finansal kayıtları korundu."
                    : "Öğrenci başarıyla silindi.";

                return RedirectToAction(nameof(Index), new
                {
                    academicPeriodId
                });
            }
            catch (DbUpdateException)
            {
                // Hata oluşursa bütün değişiklikleri geri alır.
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Öğrenci silinirken bir hata oluştu.";

                return RedirectToAction(nameof(Index));
            }
        }

        // Eğitim dönemine ait sınıf seçim listesini hazırlar.
        private async Task LoadClassroomOptionsAsync(
            StudentViewModel model,
            int academicPeriodId,
            int? currentClassroomId = null)
        {
            model.ClassroomOptions = await _context.Classrooms
                .AsNoTracking()
                .Where(c =>
                    c.AcademicPeriodId == academicPeriodId &&
                    (c.IsActive || c.Id == currentClassroomId))
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();
        }
    }
}
