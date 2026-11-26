namespace CourseTech.Entities
{
    public class FeatureSection
    {
        public int Id { get; set; }

        // Features bölümünün üst başlığı
        public string SectionTitle { get; set; } = string.Empty;

        // Üst başlığın altındaki açıklama
        public string SectionDescription { get; set; } = string.Empty;

        // Görselin solundaki büyük başlık
        public string Title { get; set; } = string.Empty;

        // Büyük başlığın altındaki açıklama
        public string Description { get; set; } = string.Empty;

        // Sağdaki görsel
        public string ImageUrl { get; set; } = string.Empty;
    }
}