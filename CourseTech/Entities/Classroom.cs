namespace CourseTech.Entities
{
    public class Classroom
    {
        // Sınıfın benzersiz kimlik numarası
        public int Id { get; set; }

        // Sınıfın adı (LGS-A, YKS-A, LGS Deneme vb.)
        public string Name { get; set; } = string.Empty;

        // Sınıfın öğrenci kapasitesi
        public int Capacity { get; set; }

        // Sınıfın açıklama bilgisi
        public string? Description { get; set; }

        // Sınıf öğretmeninin kimlik numarası
        public int? ClassTeacherId { get; set; }

        // Sınıfın sorumlu öğretmeni
        public Teacher? ClassTeacher { get; set; }

        // Sınıfın aktif olup olmadığını belirtir
        public bool IsActive { get; set; } = true;

        // Sınıfın ait olduğu eğitim döneminin kimlik numarası
        public int AcademicPeriodId { get; set; }

        // Sınıfın ait olduğu eğitim dönemi
        public AcademicPeriod AcademicPeriod { get; set; } = null!;

        // Sınıfa kayıtlı öğrenciler
        public ICollection<Student> Students { get; set; } = new List<Student>();

        // Sınıfa atanan öğretmenler
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}