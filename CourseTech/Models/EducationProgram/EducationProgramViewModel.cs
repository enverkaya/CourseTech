
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CourseTech.Models.EducationProgram
{
    public class EducationProgramViewModel
    {
        // Düzenlenecek eğitim programının kimlik numarası
        public int Id { get; set; }

        // Eğitim programının adı
        [Required(ErrorMessage = "Program adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Program adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        // Eğitim programının sekme ikonu
        [Required(ErrorMessage = "Program ikonu zorunludur.")]
        [StringLength(100, ErrorMessage = "İkon en fazla 100 karakter olabilir.")]
        public string Icon { get; set; } = string.Empty;

        // Sekmede gösterilecek kısa açıklama
        [Required(ErrorMessage = "Kısa açıklama zorunludur.")]
        [StringLength(500, ErrorMessage = "Kısa açıklama en fazla 500 karakter olabilir.")]
        public string ShortDescription { get; set; } = string.Empty;

        // Eğitim programının ana başlığı
        [Required(ErrorMessage = "Program başlığı zorunludur.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        // Eğitim programının detaylı açıklaması
        [Required(ErrorMessage = "Program açıklaması zorunludur.")]
        [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
        public string Description { get; set; } = string.Empty;

        // Eğitim programının birinci maddesi
        [Required(ErrorMessage = "Birinci madde zorunludur.")]
        [StringLength(300, ErrorMessage = "Birinci madde en fazla 300 karakter olabilir.")]
        public string FirstItem { get; set; } = string.Empty;

        // Eğitim programının ikinci maddesi
        [Required(ErrorMessage = "İkinci madde zorunludur.")]
        [StringLength(300, ErrorMessage = "İkinci madde en fazla 300 karakter olabilir.")]
        public string SecondItem { get; set; } = string.Empty;

        // Eğitim programının üçüncü maddesi
        [Required(ErrorMessage = "Üçüncü madde zorunludur.")]
        [StringLength(300, ErrorMessage = "Üçüncü madde en fazla 300 karakter olabilir.")]
        public string ThirdItem { get; set; } = string.Empty;

        // Eğitim programının dördüncü maddesi
        [Required(ErrorMessage = "Dördüncü madde zorunludur.")]
        [StringLength(300, ErrorMessage = "Dördüncü madde en fazla 300 karakter olabilir.")]
        public string FourthItem { get; set; } = string.Empty;

        // Veritabanında kayıtlı mevcut görselin yolu
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        // Admin panelinden yüklenecek yeni görsel
        public IFormFile? ImageFile { get; set; }

        // Eğitim programının ekranda gösterilme sırası
        [Range(1, 4, ErrorMessage = "Program sırası 1 ile 4 arasında olmalıdır.")]
        public int DisplayOrder { get; set; }
    }

    public class EducationProgramIndexViewModel
    {
        // Tek Index ekranında yönetilecek dört eğitim programı
        public List<EducationProgramViewModel> Programs { get; set; } = new();
    }
}
