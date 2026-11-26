namespace CourseTech.Models.Payment
{
    public class PaymentListViewModel
    {
        // Seçilen eğitim dönemine ait tahsilat kayıtları.
        public List<PaymentListItemViewModel> Payments { get; set; } = new();

        // Öğrenci adına göre arama.
        // Silinmiş öğrencilerin tahsilatları da aranabilir.
        public string? SearchTerm { get; set; }

        // Ödeme yöntemine göre filtreleme.
        public string? PaymentMethod { get; set; }

        // Tahsilat durumuna göre filtreleme.
        public bool? IsCancelled { get; set; }

        // Mevcut sayfa.
        public int Page { get; set; } = 1;

        // Sayfa başına kayıt sayısı.
        public int PageSize { get; set; } = 10;

        // Filtrelemeye uygun toplam kayıt sayısı.
        public int TotalCount { get; set; }

        // Toplam sayfa sayısı.
        public int TotalPages =>
            Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));

        // Seçilen eğitim dönemindeki filtrelemeye uygun
        // ve iptal edilmemiş tahsilatların toplam tutarı.
        public decimal TotalPaidAmount { get; set; }

        // Ödeme yöntemi seçim listesi.
        public List<string> PaymentMethods { get; set; } = new();
    }
}