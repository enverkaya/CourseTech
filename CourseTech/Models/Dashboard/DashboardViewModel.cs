namespace CourseTech.Models.Dashboard
{
    // Dashboard sayfasında gösterilecek tüm bilgileri taşır.
    public class DashboardViewModel
    {
        // Seçilen eğitim döneminin kimlik numarası.
        // Eğitim dönemi bulunmuyorsa null olabilir.
        public int? AcademicPeriodId { get; set; }

        // Seçilen eğitim döneminin adı.
        public string AcademicPeriodName { get; set; } = string.Empty;

        // Seçilen eğitim döneminin aktiflik durumu.
        public bool IsAcademicPeriodActive { get; set; }

        // Seçilen eğitim dönemindeki toplam öğrenci sayısı.
        public int TotalStudentCount { get; set; }

        // Sistemde kayıtlı toplam öğretmen sayısı.
        public int TotalTeacherCount { get; set; }

        // Sistemdeki aktif öğretmen sayısı.
        public int ActiveTeacherCount { get; set; }

        // Sistemdeki pasif öğretmen sayısı.
        public int InactiveTeacherCount { get; set; }

        // Sistemde kayıtlı toplam eğitim programı sayısı.
        public int TotalEducationProgramCount { get; set; }

        // Seçilen eğitim dönemindeki toplam sınıf sayısı.
        public int TotalClassroomCount { get; set; }

        // Seçilen eğitim dönemindeki toplam ödeme planı tutarı.
        // Silinmiş öğrencilere ait ödeme planları da dahildir.
        public decimal TotalPaymentPlanAmount { get; set; }

        // Seçilen eğitim dönemindeki toplam geçerli tahsilat tutarı.
        // İptal edilen tahsilatlar hesaplamaya dahil edilmez.
        public decimal TotalPaidAmount { get; set; }

        // Seçilen eğitim dönemindeki toplam kalan borç tutarı.
        // Silinmiş öğrencilerin kalan borçları da dahildir.
        public decimal TotalRemainingAmount { get; set; }

        // Henüz okunmamış iletişim mesajlarının sayısı.
        public int UnreadMessageCount { get; set; }

        // Kullanıcının öğretmen bilgilerini görüntüleme yetkisi.
        public bool CanViewTeachers { get; set; }

        // Kullanıcının yöneticiye özel içerikleri görüntüleme yetkisi.
        public bool CanViewAdminContent { get; set; }

        // Seçilen eğitim döneminde en son kayıt edilen öğrenciler.
        public List<DashboardStudentViewModel> RecentStudents { get; set; } = [];

        // Sisteme en son eklenen öğretmenler.
        public List<DashboardTeacherViewModel> RecentTeachers { get; set; } = [];

        // Web sitesi üzerinden gönderilen son iletişim mesajları.
        public List<DashboardContactMessageViewModel> RecentMessages { get; set; } = [];

        // Eğitim programları ve seçilen dönemdeki öğrenci sayıları.
        public List<DashboardEducationProgramViewModel> EducationPrograms { get; set; } = [];

        // Seçilen dönemdeki öğrencilerin eğitim türlerine göre dağılımı.
        public List<DashboardEducationDistributionViewModel> EducationDistribution { get; set; } = [];

        // Dashboard üzerinde gösterilecek son sistem aktiviteleri.
        public List<DashboardActivityViewModel> RecentActivities { get; set; } = [];
    }

    // Dashboard üzerinde gösterilecek öğrenci bilgilerini taşır.
    public class DashboardStudentViewModel
    {
        // Öğrencinin benzersiz kimlik numarası.
        public int Id { get; set; }

        // Öğrencinin adı ve soyadı.
        public string FullName { get; set; } = string.Empty;

        // Öğrencinin kayıtlı olduğu eğitim türü.
        public string EducationType { get; set; } = string.Empty;

        // Öğrencinin kayıtlı olduğu sınıfın adı.
        // Sınıfı bulunmuyorsa "Sınıf Atanmamış" olarak gösterilir.
        public string ClassroomName { get; set; } = string.Empty;

        // Öğrencinin sisteme kayıt edildiği tarih.
        public DateTime RegistrationDate { get; set; }
    }

    // Dashboard üzerinde gösterilecek öğretmen bilgilerini taşır.
    public class DashboardTeacherViewModel
    {
        // Öğretmenin benzersiz kimlik numarası.
        public int Id { get; set; }

        // Öğretmenin adı ve soyadı.
        public string FullName { get; set; } = string.Empty;

        // Öğretmenin görev yaptığı branş.
        public string Branch { get; set; } = string.Empty;

        // Öğretmenin aktiflik durumu.
        public bool IsActive { get; set; }
    }

    // Dashboard üzerinde gösterilecek iletişim mesajlarını taşır.
    public class DashboardContactMessageViewModel
    {
        // İletişim mesajının benzersiz kimlik numarası.
        public int Id { get; set; }

        // Mesajı gönderen kişinin adı ve soyadı.
        public string FullName { get; set; } = string.Empty;

        // İletişim mesajının konusu.
        public string Subject { get; set; } = string.Empty;

        // Mesajın oluşturulduğu tarih.
        public DateTime CreatedDate { get; set; }

        // Mesajın okunup okunmadığını belirtir.
        public bool IsRead { get; set; }
    }

    // Dashboard üzerinde gösterilecek eğitim programlarını taşır.
    public class DashboardEducationProgramViewModel
    {
        // Eğitim programının benzersiz kimlik numarası.
        public int Id { get; set; }

        // Eğitim programının adı.
        public string Name { get; set; } = string.Empty;

        // Eğitim programının gösterim sırası.
        public int DisplayOrder { get; set; }

        // Seçilen eğitim döneminde programa kayıtlı öğrenci sayısı.
        public int StudentCount { get; set; }
    }

    // Öğrencilerin eğitim türlerine göre dağılımını taşır.
    public class DashboardEducationDistributionViewModel
    {
        // Öğrencilerin kayıtlı olduğu eğitim türü.
        public string EducationType { get; set; } = string.Empty;

        // Seçilen dönemde ilgili eğitim türündeki öğrenci sayısı.
        public int StudentCount { get; set; }
    }

    // Dashboard üzerinde gösterilecek sistem aktivitelerini taşır.
    public class DashboardActivityViewModel
    {
        // Aktivitenin türü.
        // Student, Message veya Payment olabilir.
        public string ActivityType { get; set; } = string.Empty;

        // Aktivitenin başlığı.
        public string Title { get; set; } = string.Empty;

        // Aktiviteye ait açıklama bilgisi.
        public string Description { get; set; } = string.Empty;

        // Aktivitenin gerçekleştiği tarih.
        public DateTime OccurredAt { get; set; }
    }
}