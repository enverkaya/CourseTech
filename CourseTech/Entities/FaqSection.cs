namespace CourseTech.Entities
{
    public class FaqSection
    {
        // SSS bölümünün benzersiz kimlik numarası
        public int Id { get; set; }

        // Sağdaki kutunun ikonu
        public string Icon { get; set; } = string.Empty;

        // Sağdaki kutunun başlığı
        public string Title { get; set; } = string.Empty;

        // Sağdaki kutunun açıklama metni
        public string Description { get; set; } = string.Empty;

        // Butonun üzerinde yazacak metin
        public string ButtonText { get; set; } = string.Empty;

        // Butonun yönlendireceği bağlantı adresi
        public string ButtonUrl { get; set; } = string.Empty;
    }
}