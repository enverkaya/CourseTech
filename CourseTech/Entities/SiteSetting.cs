
namespace CourseTech.Entities
{
    public class SiteSetting
    {
        // Site ayarları kaydının benzersiz kimlik numarası
        public int Id { get; set; }

        // Header ve Footer bölümlerinde gösterilecek kurum adı
        public string SiteName { get; set; } = string.Empty;

        // İletişim bölümünün ana başlığı (Contact)
        public string ContactTitle { get; set; } = string.Empty;

        // İletişim bölümünün ana başlığının altındaki açıklama
        public string ContactDescription { get; set; } = string.Empty;

        // Sol taraftaki iletişim bilgilerinin başlığı (Connect With Us)
        public string ContactInfoTitle { get; set; } = string.Empty;

        // Sol taraftaki iletişim bilgilerinin açıklaması
        public string ContactInfoDescription { get; set; } = string.Empty;

        // Kurumun açık adresi
        public string Address { get; set; } = string.Empty;

        // Kurumun iletişim e-posta adresi
        public string Email { get; set; } = string.Empty;

        // Kurumun iletişim telefon numarası
        public string PhoneNumber { get; set; } = string.Empty;

        // Kurumun çalışma günleri ve saatleri
        public string WorkingHours { get; set; } = string.Empty;

        // Kurumun Facebook sayfasının bağlantı adresi
        public string? FacebookUrl { get; set; }

        // Kurumun Instagram hesabının bağlantı adresi
        public string? InstagramUrl { get; set; }

        // Kurumun YouTube kanalının bağlantı adresi
        public string? YoutubeUrl { get; set; }

        // Sağ taraftaki iletişim formunun başlığı (Send Us Message)
        public string ContactFormTitle { get; set; } = string.Empty;

        // Sağ taraftaki iletişim formunun başlığının altındaki açıklama
        public string ContactFormDescription { get; set; } = string.Empty;
    }
}
