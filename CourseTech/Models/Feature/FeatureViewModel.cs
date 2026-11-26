
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CourseTech.Models.Feature
{
    public class FeatureViewModel
    {
        // Features bölümünün kimlik numarası
        public int Id { get; set; }

        // Bölümün üst başlığı
        [Required(ErrorMessage = "Bölüm başlığı zorunludur.")]
        [StringLength(150)]
        public string SectionTitle { get; set; } = string.Empty;

        // Üst başlığın altındaki açıklama
        [Required(ErrorMessage = "Bölüm açıklaması zorunludur.")]
        [StringLength(500)]
        public string SectionDescription { get; set; } = string.Empty;

        // Görselin solundaki büyük başlık
        [Required(ErrorMessage = "Ana başlık zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // Büyük başlığın altındaki açıklama
        [Required(ErrorMessage = "Ana açıklama zorunludur.")]
        [StringLength(1500)]
        public string Description { get; set; } = string.Empty;

        // Veritabanındaki mevcut görselin yolu
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        // Bilgisayardan yüklenecek yeni görsel
        public IFormFile? ImageFile { get; set; }

        // Features bölümündeki bilgi kartları
        public List<FeatureCardViewModel> Cards { get; set; } = new();
    }

    public class FeatureCardViewModel
    {
        // Kartın kimlik numarası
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

        // Kartın birinci küçük etiketi
        [StringLength(100)]
        public string FirstTag { get; set; } = string.Empty;

        // Kartın ikinci küçük etiketi
        [StringLength(100)]
        public string SecondTag { get; set; } = string.Empty;

        // Kartın ekrandaki sıralaması
        public int DisplayOrder { get; set; }
    }
}
