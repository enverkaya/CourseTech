namespace CourseTech.Entities
{
    public class Installment
    {
        // Taksitin benzersiz kimlik numarası
        public int Id { get; set; }

        // Taksitin sıra numarası
        public int InstallmentNumber { get; set; }

        // Taksitin toplam tutarı
        public decimal Amount { get; set; }

        // Taksitin son ödeme tarihi
        public DateTime DueDate { get; set; }

        // Taksit hakkında açıklama
        public string? Description { get; set; }

        // Taksitin bağlı olduğu ödeme planının kimlik numarası
        public int StudentPaymentPlanId { get; set; }

        // Taksitin bağlı olduğu ödeme planı
        public StudentPaymentPlan StudentPaymentPlan { get; set; } = null!;

        // Taksitin ait olduğu eğitim döneminin kimlik numarası
        public int AcademicPeriodId { get; set; }

        // Taksitin ait olduğu eğitim dönemi
        public AcademicPeriod AcademicPeriod { get; set; } = null!;

        // Taksit için yapılan tahsilatlar
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}