namespace CourseTech.Models.Teacher
{
    public class TeacherDetailsViewModel
    {
        // Öğretmenin benzersiz kimlik numarası
        public int Id { get; set; }

        // Öğretmenin adı ve soyadı
        public string FullName { get; set; } = string.Empty;

        // Öğretmenin branşı
        public string Branch { get; set; } = string.Empty;

        // Öğretmen hakkında açıklama
        public string Description { get; set; } = string.Empty;

        // Öğretmenin fotoğraf yolu
        public string? ImageUrl { get; set; }

        // Öğretmenin telefon numarası
        public string PhoneNumber { get; set; } = string.Empty;

        // Öğretmenin e-posta adresi
        public string? Email { get; set; }

        // Öğretmenin aktiflik durumu
        public bool IsActive { get; set; }

        // Öğretmenin web sitesinde gösterilip gösterilmeyeceği
        public bool ShowOnWebsite { get; set; }

        // Öğretmenin web sitesindeki gösterim sırası
        public int DisplayOrder { get; set; }

        // Öğretmenin görev yaptığı sınıflar
        public List<TeacherClassroomViewModel> Classrooms { get; set; } = new();
    }

    public class TeacherClassroomViewModel
    {
        // Sınıfın benzersiz kimlik numarası
        public int Id { get; set; }

        // Sınıfın adı
        public string Name { get; set; } = string.Empty;

        // Sınıfın öğrenci kapasitesi
        public int Capacity { get; set; }

        // Sınıfa kayıtlı öğrenci sayısı
        public int StudentCount { get; set; }

        // Öğretmenin ilgili sınıfta sınıf öğretmeni olup olmadığı
        public bool IsClassTeacher { get; set; }

        // Sınıfın ait olduğu eğitim döneminin kimlik numarası
        public int AcademicPeriodId { get; set; }

        // Sınıfın ait olduğu eğitim döneminin adı
        public string AcademicPeriodName { get; set; } = string.Empty;

        // Sınıfın ait olduğu eğitim döneminin aktiflik durumu
        public bool IsAcademicPeriodActive { get; set; }
    }
}