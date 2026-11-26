
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CourseTech.Models.HomeSlider
{
    public class HomeSliderViewModel
    {
        // Güncellenecek HomeSlider kaydının benzersiz kimlik numarası
        public int Id { get; set; }

        // ==================== HERO İÇERİĞİ ====================

        // Hero bölümünün ana başlığı
        [Required(ErrorMessage = "Ana başlık zorunludur.")]
        [StringLength(200, ErrorMessage = "Ana başlık en fazla 200 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        // Ana başlığın altındaki küçük başlık
        [Required(ErrorMessage = "Alt başlık zorunludur.")]
        [StringLength(200, ErrorMessage = "Alt başlık en fazla 200 karakter olabilir.")]
        public string Subtitle { get; set; } = string.Empty;

        // Hero bölümünün açıklama metni
        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
        public string Description { get; set; } = string.Empty;

        // ==================== HERO GÖRSELİ ====================

        // Veritabanında kayıtlı mevcut Hero görselinin yolu
        public string? ImageUrl { get; set; }

        // Bilgisayardan yüklenecek yeni Hero görseli
        public IFormFile? ImageFile { get; set; }

        // ==================== BİRİNCİ BUTON ====================

        // Birinci butonun üzerinde gösterilecek metin
        [Required(ErrorMessage = "Birinci buton metni zorunludur.")]
        [StringLength(100)]
        public string ButtonText { get; set; } = string.Empty;

        // Birinci butonun yönlendireceği bağlantı adresi
        [Required(ErrorMessage = "Birinci buton bağlantısı zorunludur.")]
        [StringLength(500)]
        [SafeButtonUrl]
        public string ButtonUrl { get; set; } = string.Empty;

        // ==================== İKİNCİ BUTON ====================

        // İkinci butonun üzerinde gösterilecek metin
        [StringLength(100)]
        public string? SecondButtonText { get; set; }

        // İkinci butonun yönlendireceği bağlantı adresi
        [StringLength(500)]
        [SafeButtonUrl]
        public string? SecondButtonUrl { get; set; }

        // ==================== BİRİNCİ BİLGİ KARTI ====================

        // Hero görseli üzerindeki birinci kartın başlığı
        [StringLength(150)]
        public string? FirstCardTitle { get; set; }

        // Hero görseli üzerindeki birinci kartın açıklaması
        [StringLength(500)]
        public string? FirstCardDescription { get; set; }

        // Hero görseli üzerindeki birinci kartın ikon sınıfı
        [StringLength(100)]
        public string? FirstCardIcon { get; set; }

        // ==================== İKİNCİ BİLGİ KARTI ====================

        // Hero görseli üzerindeki ikinci kartın başlığı
        [StringLength(150)]
        public string? SecondCardTitle { get; set; }

        // Hero görseli üzerindeki ikinci kartın açıklaması
        [StringLength(500)]
        public string? SecondCardDescription { get; set; }

        // Hero görseli üzerindeki ikinci kartın ikon sınıfı
        [StringLength(100)]
        public string? SecondCardIcon { get; set; }
    }
}
