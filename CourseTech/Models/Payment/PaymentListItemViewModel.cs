namespace CourseTech.Models.Payment
{
    public class PaymentListItemViewModel
    {
        // Tahsilatın kimlik numarası.
        public int Id { get; set; }

        // Tahsilat sırasında saklanan öğrencinin adı ve soyadı.
        // Öğrenci silinse bile bu bilgiler korunur.
        public string StudentFullName { get; set; } = string.Empty;

        // Tahsilatın bağlı olduğu ödeme planının kimlik numarası.
        public int StudentPaymentPlanId { get; set; }

        // Tahsilat sırasında saklanan taksit numarası.
        // Boşsa genel ödemedir.
        public int? InstallmentNumber { get; set; }

        // Tahsil edilen tutar.
        public decimal Amount { get; set; }

        // Tahsilatın gerçekleştiği tarih.
        public DateTime PaymentDate { get; set; }

        // Ödeme yöntemi.
        public string PaymentMethod { get; set; } = string.Empty;

        // Tahsilatın iptal edilme durumu.
        public bool IsCancelled { get; set; }

        // Tahsilat açıklaması.
        public string? Description { get; set; }
    }
}