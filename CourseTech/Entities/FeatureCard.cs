namespace CourseTech.Entities
{
    public class FeatureCard
    {
        // Özellik kartının benzersiz kimlik numarası
        public int Id { get; set; }

        // Kartın başlığı
        public string Title { get; set; } = string.Empty;

        // Kartın açıklama metni
        public string Description { get; set; } = string.Empty;

        // Kartta gösterilecek ikonun CSS sınıfı
        public string Icon { get; set; } = string.Empty;

        // Kartın birinci küçük etiketinin metni
        public string FirstTag { get; set; } = string.Empty;

        // Kartın ikinci küçük etiketinin metni
        public string SecondTag { get; set; } = string.Empty;

        // Kartın ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}