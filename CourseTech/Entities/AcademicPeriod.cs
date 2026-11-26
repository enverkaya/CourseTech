namespace CourseTech.Entities
{
    public class AcademicPeriod
    {
        // Eğitim döneminin benzersiz kimlik numarası
        public int Id { get; set; }

        // Eğitim döneminin adı (2026 - 2027 vb.)
        public string Name { get; set; } = string.Empty;

        // Eğitim döneminin başlangıç tarihi
        public DateTime StartDate { get; set; }

        // Eğitim döneminin bitiş tarihi
        public DateTime EndDate { get; set; }

        // Eğitim döneminin aktif olup olmadığı
        public bool IsActive { get; set; } = false;
    }
}