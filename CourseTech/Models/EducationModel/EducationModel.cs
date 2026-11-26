using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.EducationModel
{
    public class EducationModelViewModel
    {
        // Eğitim modelleri bölümündeki dört kart
        [MinLength(4, ErrorMessage = "Dört eğitim modeli bulunmalıdır.")]
        [MaxLength(4, ErrorMessage = "En fazla dört eğitim modeli olabilir.")]
        public List<EducationModelCardViewModel> Cards { get; set; } = new();
    }

    public class EducationModelCardViewModel
    {
        // Eğitim modelinin kimlik numarası
        public int Id { get; set; }

        // Eğitim modelinin başlığı
        [Required(ErrorMessage = "Eğitim modeli başlığı zorunludur.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        // Eğitim modelinin açıklaması
        [Required(ErrorMessage = "Eğitim modeli açıklaması zorunludur.")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        // Kartta gösterilecek Bootstrap ikon sınıfı
        [Required(ErrorMessage = "Eğitim modeli ikonu zorunludur.")]
        [StringLength(100)]
        public string Icon { get; set; } = string.Empty;

        // Eğitim modelinin birinci özelliği
        [Required(ErrorMessage = "Birinci özellik zorunludur.")]
        [StringLength(300)]
        public string FirstFeature { get; set; } = string.Empty;

        // Eğitim modelinin ikinci özelliği
        [Required(ErrorMessage = "İkinci özellik zorunludur.")]
        [StringLength(300)]
        public string SecondFeature { get; set; } = string.Empty;

        // Eğitim modelinin üçüncü özelliği
        [Required(ErrorMessage = "Üçüncü özellik zorunludur.")]
        [StringLength(300)]
        public string ThirdFeature { get; set; } = string.Empty;

        // Eğitim modelinin dördüncü özelliği
        [Required(ErrorMessage = "Dördüncü özellik zorunludur.")]
        [StringLength(300)]
        public string FourthFeature { get; set; } = string.Empty;

        // Kartın ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}
