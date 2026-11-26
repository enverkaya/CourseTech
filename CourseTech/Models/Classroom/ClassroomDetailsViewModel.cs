
namespace CourseTech.Models.Classroom
{
    public class ClassroomDetailsViewModel
    {
        // Sınıfın benzersiz kimlik numarası.
        public int Id { get; set; }

        // Sınıfın adı.
        public string Name { get; set; } = string.Empty;

        // Sınıfın maksimum öğrenci kapasitesi.
        public int Capacity { get; set; }

        // Sınıf hakkında açıklama.
        public string? Description { get; set; }

        // Sınıfın aktiflik durumu.
        public bool IsActive { get; set; }

        // Sınıfa kayıtlı toplam öğrenci sayısı.
        public int StudentCount { get; set; }

        // Sınıfın doluluk oranını yüzde olarak hesaplar.
        public double OccupancyRate =>
            Capacity > 0
                ? Math.Round((double)StudentCount / Capacity * 100, 1)
                : 0;

        // Sınıfın sorumlu öğretmen bilgileri.
        public ClassroomTeacherViewModel? ClassTeacher { get; set; }

        // Sınıfa atanmış ders öğretmenlerinin listesi.
        public List<ClassroomTeacherViewModel> Teachers { get; set; } = new();

        // Sınıfa kayıtlı öğrencilerin listesi.
        public List<ClassroomStudentViewModel> Students { get; set; } = new();
    }

    public class ClassroomTeacherViewModel
    {
        // Öğretmenin benzersiz kimlik numarası.
        public int Id { get; set; }

        // Öğretmenin adı ve soyadı.
        public string FullName { get; set; } = string.Empty;

        // Öğretmenin branşı.
        public string? Branch { get; set; }

        // Öğretmenin telefon numarası.
        public string? PhoneNumber { get; set; }
    }

    public class ClassroomStudentViewModel
    {
        // Öğrencinin benzersiz kimlik numarası.
        public int Id { get; set; }

        // Öğrencinin adı.
        public string FirstName { get; set; } = string.Empty;

        // Öğrencinin soyadı.
        public string LastName { get; set; } = string.Empty;

        // Öğrencinin telefon numarası.
        public string? PhoneNumber { get; set; }

        // Öğrencinin kayıtlı olduğu eğitim türü.
        public string? EducationType { get; set; }
    }
}
