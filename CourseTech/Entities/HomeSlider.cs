namespace CourseTech.Entities
{
    public class HomeSlider
    {
        // Benzersiz kimlik numarası
        public int Id { get; set; }

        // Hero bölümünün ana başlığı
        public string Title { get; set; } = string.Empty;

        // Ana başlığın altındaki küçük başlık
        public string Subtitle { get; set; } = string.Empty;

        // Hero bölümünün açıklama metni
        public string Description { get; set; } = string.Empty;

        // Hero bölümünde gösterilecek ana görselin dosya yolu
        public string ImageUrl { get; set; } = string.Empty;

        // Birinci butonun üzerinde yazacak metin
        public string ButtonText { get; set; } = string.Empty;

        // Birinci butonun yönlendireceği bağlantı adresi
        public string ButtonUrl { get; set; } = string.Empty;

        // İkinci butonun üzerinde yazacak metin
        public string? SecondButtonText { get; set; }

        // İkinci butonun yönlendireceği bağlantı adresi
        public string? SecondButtonUrl { get; set; }

        // Görsel üzerindeki birinci kartın başlığı
        public string? FirstCardTitle { get; set; }

        // Görsel üzerindeki birinci kartın açıklaması
        public string? FirstCardDescription { get; set; }

        // Görsel üzerindeki birinci kartın ikonu
        public string? FirstCardIcon { get; set; }

        // Görsel üzerindeki ikinci kartın başlığı
        public string? SecondCardTitle { get; set; }

        // Görsel üzerindeki ikinci kartın açıklaması
        public string? SecondCardDescription { get; set; }

        // Görsel üzerindeki ikinci kartın ikonu
        public string? SecondCardIcon { get; set; }
    }
}