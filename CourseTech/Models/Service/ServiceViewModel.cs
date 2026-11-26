using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.Service
{
    public class ServiceViewModel
    {
        // Services bölümünün kimlik numarası
        public int Id { get; set; }

        // Bölümün üst başlığı
        [Required(ErrorMessage = "Bölüm başlığı zorunludur.")]
        [StringLength(150)]
        public string SectionTitle { get; set; } = string.Empty;

        // Bölümün üst açıklaması
        [Required(ErrorMessage = "Bölüm açıklaması zorunludur.")]
        [StringLength(500)]
        public string SectionDescription { get; set; } = string.Empty;

        // Ana içeriğin küçük başlığı
        [Required(ErrorMessage = "Alt başlık zorunludur.")]
        [StringLength(150)]
        public string Subtitle { get; set; } = string.Empty;

        // Ana içeriğin büyük başlığı
        [Required(ErrorMessage = "Ana başlık zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // Ana içeriğin açıklaması
        [Required(ErrorMessage = "Ana açıklama zorunludur.")]
        [StringLength(1500)]
        public string Description { get; set; } = string.Empty;

        // Veritabanında kayıtlı mevcut görsel yolu
        public string? ImageUrl { get; set; }

        // Admin panelinden yüklenecek yeni görsel
        public IFormFile? ImageFile { get; set; }

        // Services bölümündeki altı hizmet kartı
        [MinLength(6, ErrorMessage = "Altı hizmet kartı bulunmalıdır.")]
        [MaxLength(6, ErrorMessage = "En fazla altı hizmet kartı olabilir.")]
        public List<ServiceCardViewModel> Cards { get; set; } = new();
    }

    public class ServiceCardViewModel
    {
        // Hizmet kartının kimlik numarası
        public int Id { get; set; }

        // Kartın başlığı
        [Required(ErrorMessage = "Kart başlığı zorunludur.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        // Kartın açıklaması
        [Required(ErrorMessage = "Kart açıklaması zorunludur.")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Kartın ikon sınıfı
        [Required(ErrorMessage = "Kart ikonu zorunludur.")]
        [StringLength(100)]
        public string Icon { get; set; } = string.Empty;

        // Kartın ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}