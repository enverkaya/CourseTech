using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.AcademicPeriod
{
    public class AcademicPeriodViewModel
    {
        // Eğitim döneminin kimlik numarası.
        public int Id { get; set; }

        // Eğitim döneminin adı. Örnek: 2026-2027
        [Required(ErrorMessage = "Eğitim dönemi adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Dönem adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Eğitim Dönemi")]
        public string Name { get; set; } = string.Empty;

        // Eğitim döneminin başlangıç tarihi.
        [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Başlangıç Tarihi")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        // Eğitim döneminin bitiş tarihi.
        [Required(ErrorMessage = "Bitiş tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Bitiş Tarihi")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);
    }
}