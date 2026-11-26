namespace CourseTech.Models.Payment
{
    public class PaymentDetailsViewModel
    {
        // Tahsilatın kimlik numarası.
        public int Id { get; set; }

        // Tahsilat sırasında saklanan öğrencinin adı ve soyadı.
        public string StudentFullName { get; set; } = string.Empty;

        // Tahsilat sırasında saklanan öğrencinin eğitim türü.
        public string StudentEducationType { get; set; } = string.Empty;

        // Tahsilat sırasında saklanan öğrencinin sınıf adı.
        public string? StudentClassroomName { get; set; }

        // Öğrencinin silinip silinmediği.
        public bool IsStudentDeleted { get; set; }

        // Tahsilatın ait olduğu eğitim döneminin kimlik numarası.
        public int AcademicPeriodId { get; set; }

        // Tahsilatın ait olduğu eğitim döneminin adı.
        public string AcademicPeriodName { get; set; } = string.Empty;

        // Ödeme planının kimlik numarası.
        public int StudentPaymentPlanId { get; set; }

        // Taksit numarası. Boşsa genel ödemedir.
        public int? InstallmentNumber { get; set; }

        // Tahsilat tutarı.
        public decimal Amount { get; set; }

        // Tahsilat tarihi.
        public DateTime PaymentDate { get; set; }

        // Ödeme yöntemi.
        public string PaymentMethod { get; set; } = string.Empty;

        // Tahsilat açıklaması.
        public string? Description { get; set; }

        // Tahsilatın iptal edilip edilmediği.
        public bool IsCancelled { get; set; }

        // İptal nedeni.
        public string? CancellationReason { get; set; }

        // İptal tarihi.
        public DateTime? CancelledDate { get; set; }

        // İptali gerçekleştiren kullanıcının kimlik numarası.
        public string? CancelledByUserId { get; set; }
    }
}