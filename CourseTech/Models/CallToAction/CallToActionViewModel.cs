using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.CallToAction
{
    public class CallToActionViewModel
    {
        // CTA bölümünün kimlik numarası
        public int Id { get; set; }

        // Bölümün küçük başlığı
        [Required(ErrorMessage = "Küçük başlık zorunludur.")]
        [StringLength(150)]
        public string Subtitle { get; set; } = string.Empty;

        // Bölümün ana başlığı
        [Required(ErrorMessage = "Ana başlık zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // Ana başlığın altındaki açıklama
        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        // Birinci avantaj etiketi
        [Required(ErrorMessage = "Birinci etiket zorunludur.")]
        [StringLength(100)]
        public string FirstTag { get; set; } = string.Empty;

        // İkinci avantaj etiketi
        [Required(ErrorMessage = "İkinci etiket zorunludur.")]
        [StringLength(100)]
        public string SecondTag { get; set; } = string.Empty;

        // Üçüncü avantaj etiketi
        [Required(ErrorMessage = "Üçüncü etiket zorunludur.")]
        [StringLength(100)]
        public string ThirdTag { get; set; } = string.Empty;

        // Veritabanında kayıtlı mevcut görsel
        public string? ImageUrl { get; set; }

        // Admin panelinden yüklenecek yeni görsel
        public IFormFile? ImageFile { get; set; }

        // Butonun üzerinde gösterilecek metin
        [Required(ErrorMessage = "Buton metni zorunludur.")]
        [StringLength(100)]
        public string ButtonText { get; set; } = string.Empty;

        // Butonun yönlendireceği bağlantı
        [Required(ErrorMessage = "Buton bağlantısı zorunludur.")]
        [StringLength(500)]
        [SafeButtonUrl]
        public string ButtonUrl { get; set; } = string.Empty;
    }
}
