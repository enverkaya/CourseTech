using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CourseTech.Models.Payment
{
    public class PaymentCancelViewModel
    {
        // İptal edilecek tahsilatın kimlik numarası.
        [Range(1, int.MaxValue, ErrorMessage = "Geçersiz tahsilat kaydı.")]
        public int Id { get; set; }

        // İptal edilecek tahsilat tutarı.
        // Yalnızca veritabanından alınır.
        [BindNever]
        [ValidateNever]
        public decimal Amount { get; set; }

        // Tahsilat sırasında saklanan öğrencinin adı ve soyadı.
        // Öğrenci silinse bile bu bilgiler görüntülenebilir.
        [BindNever]
        [ValidateNever]
        public string StudentFullName { get; set; } = string.Empty;

        // Tahsilatın iptal edilme nedeni.
        [Required(ErrorMessage = "İptal nedeni zorunludur.")]
        [StringLength(500,
            ErrorMessage = "İptal nedeni en fazla 500 karakter olabilir.")]
        [Display(Name = "İptal Nedeni")]
        public string CancellationReason { get; set; } = string.Empty;
    }
}