namespace CourseTech.Entities
{
    public class ServiceSection
    {
        // Sunduğumuz İmkânlar bölümünün benzersiz kimlik numarası
        public int Id { get; set; }

        // Bölümün üst başlığı
        public string SectionTitle { get; set; } = string.Empty;

        // Üst başlığın altındaki açıklama metni
        public string SectionDescription { get; set; } = string.Empty;

        // Bölümde gösterilecek ana görselin dosya yolu
        public string ImageUrl { get; set; } = string.Empty;

        // Görselin altındaki içerik alanının küçük başlığı
        public string Subtitle { get; set; } = string.Empty;

        // İçerik alanının büyük başlığı
        public string Title { get; set; } = string.Empty;

        // Büyük başlığın altındaki açıklama metni
        public string Description { get; set; } = string.Empty;
    }
}