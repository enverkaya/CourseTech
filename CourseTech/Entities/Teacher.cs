namespace CourseTech.Entities
{
    public class Teacher
    {
        // Öğretmenin benzersiz kimlik numarası
        public int Id { get; set; }

        // Öğretmenin adı ve soyadı
        public string FullName { get; set; } = string.Empty;

        // Öğretmenin branşı (Matematik, Türkçe, Fizik vb.)
        public string Branch { get; set; } = string.Empty;

        // Öğretmen hakkında kısa açıklama
        public string Description { get; set; } = string.Empty;

        // Öğretmenin fotoğrafının dosya yolu
        public string ImageUrl { get; set; } = string.Empty;

        // Öğretmenin telefon numarası
        public string PhoneNumber { get; set; } = string.Empty;

        // Öğretmenin e-posta adresi
        public string? Email { get; set; }

        // Öğretmenin aktif olarak çalışıp çalışmadığı
        public bool IsActive { get; set; } = true;

        // Öğretmenin web sitesinde gösterilip gösterilmeyeceği
        public bool ShowOnWebsite { get; set; } = true;

        // Öğretmenin web sitesindeki gösterilme sırası
        public int DisplayOrder { get; set; }

        // Öğretmenin ders verdiği sınıflar
        public ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
    }
}