namespace CourseTech.Entities
{
    public class EducationProgram
    {
        // Eğitim programının benzersiz kimlik numarası
        public int Id { get; set; }

        // Eğitim programının adı (LGS, YKS, KPSS, DGS)
        public string Name { get; set; } = string.Empty;

        // Sekme üzerinde gösterilecek ikonun CSS sınıfı
        public string Icon { get; set; } = string.Empty;

        // Sekme üzerinde gösterilecek kısa açıklama
        public string ShortDescription { get; set; } = string.Empty;

        // Eğitim programının büyük başlığı
        public string Title { get; set; } = string.Empty;

        // Eğitim programının detaylı açıklama metni
        public string Description { get; set; } = string.Empty;

        // Eğitim programının birinci maddesi
        public string FirstItem { get; set; } = string.Empty;

        // Eğitim programının ikinci maddesi
        public string SecondItem { get; set; } = string.Empty;

        // Eğitim programının üçüncü maddesi
        public string ThirdItem { get; set; } = string.Empty;

        // Eğitim programının dördüncü maddesi
        public string FourthItem { get; set; } = string.Empty;

        // Eğitim programında gösterilecek görselin dosya yolu
        public string ImageUrl { get; set; } = string.Empty;

        // Eğitim programının ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}