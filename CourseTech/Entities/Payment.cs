namespace CourseTech.Entities
{
    public class Payment
    {
        // Tahsilatın benzersiz kimlik numarası
        public int Id { get; set; }

        // Aynı tahsilat işleminin tekrar kaydedilmesini önleyen kimlik
        public Guid? OperationId { get; set; }

        // Tahsil edilen ödeme tutarı
        public decimal Amount { get; set; }

        // Tahsilatın yapıldığı tarih ve saat
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        // Ödeme yöntemi
        public string PaymentMethod { get; set; } = string.Empty;

        // Tahsilat hakkında açıklama
        public string? Description { get; set; }

        // Tahsilatın iptal edilip edilmediği
        public bool IsCancelled { get; set; } = false;

        // Tahsilatın iptal edilme nedeni
        public string? CancellationReason { get; set; }

        // Tahsilatın iptal edildiği tarih ve saat
        public DateTime? CancelledDate { get; set; }

        // Tahsilatı iptal eden kullanıcının kimlik numarası
        public string? CancelledByUserId { get; set; }

        // Tahsilat sırasında öğrencinin adı
        public string StudentFirstName { get; set; } = string.Empty;

        // Tahsilat sırasında öğrencinin soyadı
        public string StudentLastName { get; set; } = string.Empty;

        // Tahsilat sırasında öğrencinin eğitim türü
        public string StudentEducationType { get; set; } = string.Empty;

        // Tahsilat sırasında öğrencinin sınıf adı
        public string? StudentClassroomName { get; set; }

        // Tahsilatın ait olduğu taksitin sıra numarası
        public int? InstallmentNumber { get; set; }

        // Tahsilatın bağlı olduğu ödeme planının kimlik numarası
        public int StudentPaymentPlanId { get; set; }

        // Tahsilatın bağlı olduğu ödeme planı
        public StudentPaymentPlan StudentPaymentPlan { get; set; } = null!;

        // Tahsilatın ait olduğu taksitin kimlik numarası
        public int? InstallmentId { get; set; }

        // Tahsilatın ait olduğu taksit
        public Installment? Installment { get; set; }

        // Tahsilatın ait olduğu eğitim döneminin kimlik numarası
        public int AcademicPeriodId { get; set; }

        // Tahsilatın ait olduğu eğitim dönemi
        public AcademicPeriod AcademicPeriod { get; set; } = null!;
    }
}