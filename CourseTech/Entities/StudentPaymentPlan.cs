namespace CourseTech.Entities
{
    public class StudentPaymentPlan
    {
        // Ödeme planının benzersiz kimlik numarası
        public int Id { get; set; }

        // Öğrenciyle anlaşılan toplam eğitim ücreti
        public decimal TotalAmount { get; set; }

        // Ödeme planının oluşturulduğu tarih
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Ödeme planının açıklaması
        public string? Description { get; set; }

        // Öğrenci silindiğinde null olacak öğrenci kimlik numarası
        public int? StudentId { get; set; }

        // Ödeme planının ait olduğu öğrenci
        public Student? Student { get; set; }

        // Öğrencinin silinmeden önceki kimlik numarası
        public int OriginalStudentId { get; set; }

        // Öğrencinin adı
        public string StudentFirstName { get; set; } = string.Empty;

        // Öğrencinin soyadı
        public string StudentLastName { get; set; } = string.Empty;

        // Öğrencinin telefon numarası
        public string? StudentPhoneNumber { get; set; }

        // Öğrencinin eğitim türü
        public string StudentEducationType { get; set; } = string.Empty;

        // Öğrencinin sınıf adı
        public string? StudentClassroomName { get; set; }

        // Öğrencinin velisinin adı ve soyadı
        public string ParentFullName { get; set; } = string.Empty;

        // Öğrencinin velisinin telefon numarası
        public string ParentPhoneNumber { get; set; } = string.Empty;

        // Öğrencinin silindiği tarih
        public DateTime? StudentDeletedDate { get; set; }

        // Ödeme planının ait olduğu eğitim döneminin kimlik numarası
        public int AcademicPeriodId { get; set; }

        // Ödeme planının ait olduğu eğitim dönemi
        public AcademicPeriod AcademicPeriod { get; set; } = null!;

        // Ödeme planına ait taksitler
        public ICollection<Installment> Installments { get; set; } = new List<Installment>();

        // Ödeme planına ait tahsilatlar
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}