namespace CourseTech.Entities
{
    public class ServiceCard
    {
        // İmkân kartının benzersiz kimlik numarası
        public int Id { get; set; }

        // İmkân kartının başlığı
        public string Title { get; set; } = string.Empty;

        // İmkân kartının açıklama metni
        public string Description { get; set; } = string.Empty;

        // İmkân kartında gösterilecek ikonun CSS sınıfı
        public string Icon { get; set; } = string.Empty;

        // İmkân kartının ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}