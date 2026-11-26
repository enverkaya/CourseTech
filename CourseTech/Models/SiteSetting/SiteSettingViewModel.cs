
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.SiteSetting
{
    public class SiteSettingViewModel
    {
        // Güncellenecek site ayarları kaydının kimlik numarası
        public int Id { get; set; }

        // ==================== GENEL AYARLAR ====================

        // Header ve Footer bölümlerinde gösterilecek kurum adı
        [Required(ErrorMessage = "Kurum adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Kurum adı en fazla 150 karakter olabilir.")]
        public string SiteName { get; set; } = string.Empty;

        // ==================== İLETİŞİM BİLGİLERİ ====================

        // Kurumun açık adresi
        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        // Kurumun iletişim e-posta adresi
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        // Kurumun iletişim telefon numarası
        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        // Kurumun çalışma günleri ve saatleri
        [Required(ErrorMessage = "Çalışma saatleri zorunludur.")]
        [StringLength(300)]
        public string WorkingHours { get; set; } = string.Empty;

        // ==================== SOSYAL MEDYA ====================

        // Kurumun Facebook sayfasının bağlantı adresi
        [Url(ErrorMessage = "Geçerli bir Facebook bağlantısı giriniz.")]
        [StringLength(500)]
        public string? FacebookUrl { get; set; }

        // Kurumun Instagram hesabının bağlantı adresi
        [Url(ErrorMessage = "Geçerli bir Instagram bağlantısı giriniz.")]
        [StringLength(500)]
        public string? InstagramUrl { get; set; }

        // Kurumun YouTube kanalının bağlantı adresi
        [Url(ErrorMessage = "Geçerli bir YouTube bağlantısı giriniz.")]
        [StringLength(500)]
        public string? YoutubeUrl { get; set; }

        // ==================== İLETİŞİM BÖLÜMÜ ====================

        // İletişim bölümünün ana başlığı
        [Required(ErrorMessage = "İletişim başlığı zorunludur.")]
        [StringLength(150)]
        public string ContactTitle { get; set; } = string.Empty;

        // İletişim bölümünün ana açıklaması
        [Required(ErrorMessage = "İletişim açıklaması zorunludur.")]
        [StringLength(1000)]
        public string ContactDescription { get; set; } = string.Empty;

        // Sol taraftaki iletişim bilgilerinin başlığı
        [Required(ErrorMessage = "İletişim bilgileri başlığı zorunludur.")]
        [StringLength(150)]
        public string ContactInfoTitle { get; set; } = string.Empty;

        // Sol taraftaki iletişim bilgilerinin açıklaması
        [Required(ErrorMessage = "İletişim bilgileri açıklaması zorunludur.")]
        [StringLength(1000)]
        public string ContactInfoDescription { get; set; } = string.Empty;

        // Sağ taraftaki iletişim formunun başlığı
        [Required(ErrorMessage = "İletişim formu başlığı zorunludur.")]
        [StringLength(150)]
        public string ContactFormTitle { get; set; } = string.Empty;

        // Sağ taraftaki iletişim formunun açıklaması
        [Required(ErrorMessage = "İletişim formu açıklaması zorunludur.")]
        [StringLength(1000)]
        public string ContactFormDescription { get; set; } = string.Empty;
    }
}
