namespace CourseTech.Models.StudentPaymentPlan
{
    public class StudentPaymentPlanListViewModel
    {
        // Listelenecek ödeme planları.
        public List<StudentPaymentPlanListItemViewModel> PaymentPlans { get; set; } = new();

        // Öğrenci adına göre arama değeri.
        public string? SearchTerm { get; set; }

        // Görüntülenen sayfa numarası.
        public int Page { get; set; } = 1;

        // Bir sayfada gösterilecek kayıt sayısı.
        public int PageSize { get; set; } = 10;

        // Toplam kayıt sayısı.
        public int TotalCount { get; set; }

        // Toplam sayfa sayısı.
        public int TotalPages =>
            Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
    }

    public class StudentPaymentPlanListItemViewModel
    {
        // Ödeme planının kimlik numarası.
        public int Id { get; set; }

        // Öğrencinin adı ve soyadı.
        // Öğrenci silinmişse ödeme planında saklanan bilgiler kullanılır.
        public string StudentFullName { get; set; } = string.Empty;

        // Toplam eğitim ücreti.
        public decimal TotalAmount { get; set; }

        // Yapılan ve iptal edilmemiş tahsilatların toplamı.
        public decimal PaidAmount { get; set; }

        // Henüz tahsil edilmemiş tutar.
        public decimal RemainingAmount => TotalAmount - PaidAmount;

        // Ödeme planının oluşturulma tarihi.
        public DateTime CreatedDate { get; set; }

        // Ödeme planındaki taksit sayısı.
        public int InstallmentCount { get; set; }
    }
}