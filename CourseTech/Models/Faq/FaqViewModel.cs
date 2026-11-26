using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.Faq
{
    public class FaqViewModel
    {
        // Sağdaki bilgi kutusunun kimlik numarası
        public int Id { get; set; }

        // Bilgi kutusunda gösterilecek Bootstrap ikon sınıfı
        [Required(ErrorMessage = "İkon zorunludur.")]
        [StringLength(100)]
        public string Icon { get; set; } = string.Empty;

        // Bilgi kutusunun başlığı
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        // Bilgi kutusunun açıklaması
        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        // Yönlendirme butonunun metni
        [Required(ErrorMessage = "Buton metni zorunludur.")]
        [StringLength(100)]
        public string ButtonText { get; set; } = string.Empty;

        // Yönlendirme butonunun bağlantısı
        [Required(ErrorMessage = "Buton bağlantısı zorunludur.")]
        [StringLength(500)]
        [SafeButtonUrl]
        public string ButtonUrl { get; set; } = string.Empty;

        // Soldaki beş sıkça sorulan soru
        [MinLength(5, ErrorMessage = "Beş soru bulunmalıdır.")]
        [MaxLength(5, ErrorMessage = "En fazla beş soru olabilir.")]
        public List<FaqQuestionViewModel> Questions { get; set; } = new();
    }

    public class FaqQuestionViewModel
    {
        // Sorunun kimlik numarası
        public int Id { get; set; }

        // Soru metni
        [Required(ErrorMessage = "Soru metni zorunludur.")]
        [StringLength(500)]
        public string Question { get; set; } = string.Empty;

        // Sorunun cevap metni
        [Required(ErrorMessage = "Cevap metni zorunludur.")]
        [StringLength(2000)]
        public string Answer { get; set; } = string.Empty;

        // Sorunun ekrandaki gösterim sırası
        public int DisplayOrder { get; set; }
    }
}
