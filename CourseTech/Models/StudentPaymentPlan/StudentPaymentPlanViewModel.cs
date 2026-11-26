using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseTech.Models.StudentPaymentPlan
{
    public class StudentPaymentPlanViewModel
    {
        // SQL decimal(18,2) alanına sığan en büyük tam TL tutarı.
        internal const string MaximumWholeAmount = "9999999999999999";
        internal const decimal MaximumWholeAmountValue = 9_999_999_999_999_999m;

        // Ödeme planının kimlik numarası.
        public int Id { get; set; }

        // Ödeme planının oluşturulacağı öğrencinin kimlik numarası.
        [Required(ErrorMessage = "Öğrenci seçilmelidir.")]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir öğrenci seçiniz.")]
        [Display(Name = "Öğrenci")]
        public int StudentId { get; set; }

        // Toplam eğitim ücreti.
        [Required(ErrorMessage = "Toplam eğitim ücreti zorunludur.")]
        [Range(typeof(decimal), "1", MaximumWholeAmount,
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Eğitim ücreti 1 TL veya daha fazla olmalıdır.")]
        [RegularExpression(@"^[0-9]+$",
            ErrorMessage = "Eğitim ücreti kuruş içermemelidir.")]
        [Display(Name = "Toplam Eğitim Ücreti")]
        public decimal TotalAmount { get; set; }

        // Ödeme planının açıklaması.
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        // Eğitim dönemine ait öğrenci seçim listesi.
        public List<SelectListItem> StudentOptions { get; set; } = new();

        // Oluşturulacak taksit sayısı.
        [Range(1, 120, ErrorMessage = "Taksit sayısı 1 ile 120 arasında olmalıdır.")]
        [Display(Name = "Taksit Sayısı")]
        public int InstallmentCount { get; set; } = 1;

        // Taksit tutarları ve vadeleri.
        public List<PaymentPlanInstallmentInputViewModel> Installments { get; set; } = new();
    }

    public class PaymentPlanInstallmentInputViewModel
    {
        // Taksitin kimlik numarası.
        public int Id { get; set; }

        // Taksitin sıra numarası.
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir taksit numarası giriniz.")]
        public int InstallmentNumber { get; set; }

        // Taksit tutarı.
        [Required(ErrorMessage = "Taksit tutarı zorunludur.")]
        [Range(typeof(decimal), "1", StudentPaymentPlanViewModel.MaximumWholeAmount,
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Taksit tutarı en az 1 TL olmalıdır.")]
        public decimal Amount { get; set; }

        // Taksitin son ödeme tarihi.
        [Required(ErrorMessage = "Son ödeme tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        // Taksitin açıklaması.
        [StringLength(500)]
        public string? Description { get; set; }
    }
}
