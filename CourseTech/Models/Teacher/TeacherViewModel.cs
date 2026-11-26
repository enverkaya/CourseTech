
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.Teacher
{
    public class TeacherViewModel
    {
        // Öğretmenin benzersiz kimlik numarası
        public int Id { get; set; }

        // Öğretmenin adı ve soyadı
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(150, ErrorMessage = "Ad soyad en fazla 150 karakter olabilir.")]
        public string FullName { get; set; } = string.Empty;

        // Öğretmenin branşı
        [Required(ErrorMessage = "Branş zorunludur.")]
        [StringLength(100, ErrorMessage = "Branş en fazla 100 karakter olabilir.")]
        public string Branch { get; set; } = string.Empty;

        // Öğretmen hakkında açıklama
        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string Description { get; set; } = string.Empty;

        // Öğretmenin mevcut fotoğraf yolu
        [StringLength(500, ErrorMessage = "Fotoğraf yolu en fazla 500 karakter olabilir.")]
        public string? ImageUrl { get; set; }

        // Öğretmenin yüklenecek yeni fotoğrafı
        public IFormFile? ImageFile { get; set; }

        // Öğretmenin telefon numarası
        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Öğretmenin e-posta adresi
        [StringLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string? Email { get; set; }

        // Öğretmenin aktiflik durumu
        public bool IsActive { get; set; } = true;

        // Öğretmenin web sitesinde gösterilip gösterilmeyeceği
        public bool ShowOnWebsite { get; set; }

        // Öğretmenin web sitesindeki gösterim sırası
        [Range(0, int.MaxValue, ErrorMessage = "Gösterim sırası negatif olamaz.")]
        public int DisplayOrder { get; set; }
    }
}
