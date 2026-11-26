using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseTech.Models.Payment
{
    public class PaymentCreateViewModel
    {
        // Aynı tahsilatın tekrar kaydedilmesini önleyen işlem kimliği.
        [Required(ErrorMessage = "İşlem kimliği zorunludur.")]
        public Guid? OperationId { get; set; }

        // Yeni tahsilatın ait olduğu ödeme planı.
        // Öğrenci silinmiş olsa bile ödeme planı seçilebilir.
        [Required(ErrorMessage = "Ödeme planı seçilmelidir.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir ödeme planı seçiniz.")]
        [Display(Name = "Ödeme Planı")]
        public int StudentPaymentPlanId { get; set; }

        // Tahsilatın ait olduğu taksit.
        // Boş bırakılırsa genel ödeme olarak kaydedilir.
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir taksit seçiniz.")]
        [Display(Name = "Taksit")]
        public int? InstallmentId { get; set; }

        // Tahsil edilecek tutar.
        [Required(ErrorMessage = "Ödeme tutarı zorunludur.")]
        [Range(1, 999999999, ErrorMessage = "Ödeme tutarı en az 1 TL olmalıdır.")]
        [Display(Name = "Ödeme Tutarı")]
        public decimal Amount { get; set; }

        // Tahsilat yöntemi.
        [Required(ErrorMessage = "Ödeme yöntemi seçilmelidir.")]
        [StringLength(50)]
        [Display(Name = "Ödeme Yöntemi")]
        public string PaymentMethod { get; set; } = string.Empty;

        // Tahsilatın gerçekleştiği tarih.
        // Ödeme planının eğitim döneminden bağımsızdır.
        [Required(ErrorMessage = "Ödeme tarihi zorunludur.")]
        [Display(Name = "Ödeme Tarihi")]
        public DateTime PaymentDate { get; set; } = DateTime.Today;

        // Tahsilat hakkında isteğe bağlı açıklama.
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        // Tüm eğitim dönemlerine ait ödeme planları.
        // Silinmiş öğrencilerin ödeme planları da dahil edilir.
        public List<SelectListItem> StudentPaymentPlanOptions { get; set; } = new();

        // Seçilen ödeme planına ait taksitler.
        public List<SelectListItem> InstallmentOptions { get; set; } = new();

        // Ödeme yöntemleri.
        public List<SelectListItem> PaymentMethodOptions { get; set; } = new();
    }
}