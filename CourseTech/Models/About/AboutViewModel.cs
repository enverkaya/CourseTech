
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.About
{
    public class AboutViewModel
    {
        // Hakkımızda kaydının kimlik numarası
        public int Id { get; set; }

        // Hakkımızda bölümünün ana başlığı
        [Required(ErrorMessage = "Ana başlık zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // Ana başlığın altındaki küçük başlık
        [Required(ErrorMessage = "Alt başlık zorunludur.")]
        [StringLength(200)]
        public string Subtitle { get; set; } = string.Empty;

        // Hakkımızda bölümünün açıklaması
        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        // Veritabanındaki mevcut görselin yolu
        public string? ImageUrl { get; set; }

        // Bilgisayardan yüklenecek yeni görsel
        public IFormFile? ImageFile { get; set; }

        // Hakkımızda bölümünde gösterilecek bilgi kartları
        public List<AboutCardViewModel> Cards { get; set; } = new();
    }

    public class AboutCardViewModel
    {
        // Bilgi kartının kimlik numarası
        public int Id { get; set; }

        // Kartın başlığı
        [Required(ErrorMessage = "Kart başlığı zorunludur.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        // Kartın açıklaması
        [Required(ErrorMessage = "Kart açıklaması zorunludur.")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Kartta gösterilecek ikonun CSS sınıfı
        [Required(ErrorMessage = "Kart ikonu zorunludur.")]
        [StringLength(100)]
        public string Icon { get; set; } = string.Empty;

        // Kartın ekrandaki sıralaması
        public int DisplayOrder { get; set; }
    }
}
