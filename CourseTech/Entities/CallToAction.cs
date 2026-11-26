namespace CourseTech.Entities
{
    public class CallToAction
    {
        // Call To Action bölümünün benzersiz kimlik numarası
        public int Id { get; set; }

        // Bölümün küçük başlığı (Fırsatı Kaçırmayın!)
        public string Subtitle { get; set; } = string.Empty;

        // Bölümün ana başlığı
        public string Title { get; set; } = string.Empty;

        // Ana başlığın altındaki açıklama metni
        public string Description { get; set; } = string.Empty;

        // Birinci küçük etiketin metni
        public string FirstTag { get; set; } = string.Empty;

        // İkinci küçük etiketin metni
        public string SecondTag { get; set; } = string.Empty;

        // Üçüncü küçük etiketin metni
        public string ThirdTag { get; set; } = string.Empty;

        // Bölümde gösterilecek görselin dosya yolu
        public string ImageUrl { get; set; } = string.Empty;

        // Butonun üzerinde yazacak metin
        public string ButtonText { get; set; } = string.Empty;

        // Butonun yönlendireceği bağlantı adresi
        public string ButtonUrl { get; set; } = string.Empty;
    }
}