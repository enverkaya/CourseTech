namespace CourseTech.Models.StudentPaymentPlan
{
    public class StudentPaymentPlanDetailsViewModel
    {
        // Ödeme planının kimlik numarası.
        public int Id { get; set; }

        // Öğrencinin kimlik numarası.
        // Öğrenci silindiğinde null olabilir.
        public int? StudentId { get; set; }

        // Öğrencinin adı ve soyadı.
        public string StudentFullName { get; set; } = string.Empty;

        // Öğrencinin telefon numarası.
        public string? StudentPhoneNumber { get; set; }

        // Toplam eğitim ücreti.
        public decimal TotalAmount { get; set; }

        // Yapılan ve iptal edilmemiş tahsilatların toplamı.
        public decimal PaidAmount { get; set; }

        // Kalan ödeme tutarı.
        public decimal RemainingAmount => TotalAmount - PaidAmount;

        // Ödeme planının oluşturulma tarihi.
        public DateTime CreatedDate { get; set; }

        // Ödeme planının açıklaması.
        public string? Description { get; set; }

        // Ödeme planına bağlı taksitler.
        public List<PaymentPlanInstallmentViewModel> Installments { get; set; } = new();

        // Ödeme planına bağlı tahsilatlar.
        public List<PaymentPlanPaymentViewModel> Payments { get; set; } = new();
    }

    public class PaymentPlanInstallmentViewModel
    {
        // Taksitin kimlik numarası.
        public int Id { get; set; }

        // Taksit sıra numarası.
        public int InstallmentNumber { get; set; }

        // Taksit tutarı.
        public decimal Amount { get; set; }

        // Taksitin son ödeme tarihi.
        public DateTime DueDate { get; set; }

        // Taksit açıklaması.
        public string? Description { get; set; }

        // Taksit için yapılan ve iptal edilmeyen tahsilatlar.
        public decimal PaidAmount { get; set; }

        // Taksitin kalan tutarı.
        public decimal RemainingAmount => Amount - PaidAmount;
    }

    public class PaymentPlanPaymentViewModel
    {
        // Tahsilatın kimlik numarası.
        public int Id { get; set; }

        // Tahsilat tutarı.
        public decimal Amount { get; set; }

        // Tahsilat tarihi.
        public DateTime PaymentDate { get; set; }

        // Ödeme yöntemi.
        public string PaymentMethod { get; set; } = string.Empty;

        // Tahsilatın bağlı olduğu taksit numarası.
        public int? InstallmentNumber { get; set; }

        // Tahsilatın iptal edilip edilmediği.
        public bool IsCancelled { get; set; }

        // Tahsilat açıklaması.
        public string? Description { get; set; }

        // İptal edilme nedeni.
        public string? CancellationReason { get; set; }
    }
}