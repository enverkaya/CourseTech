namespace CourseTech.Entities
{
    public class AboutCard
    {
        // Kartın benzersiz kimlik numarası
        public int Id { get; set; }

        // Kartın başlığı
        public string Title { get; set; } = string.Empty;

        // Kartın açıklama metni
        public string Description { get; set; } = string.Empty;

        // Kartta gösterilecek ikonun CSS sınıfı
        public string Icon { get; set; } = string.Empty;

        // Kartın ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}