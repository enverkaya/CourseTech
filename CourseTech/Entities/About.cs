namespace CourseTech.Entities
{
    public class About
    {
        // Hakkımızda kaydının benzersiz kimlik numarası
        public int Id { get; set; }

        // Hakkımızda bölümünün ana başlığı
        public string Title { get; set; } = string.Empty;

        // Ana başlığın altındaki küçük başlık
        public string Subtitle { get; set; } = string.Empty;

        // Hakkımızda bölümünün açıklama metni
        public string Description { get; set; } = string.Empty;

        // Hakkımızda bölümünde gösterilecek görselin dosya yolu
        public string ImageUrl { get; set; } = string.Empty;
    }
}