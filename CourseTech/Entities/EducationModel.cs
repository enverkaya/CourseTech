namespace CourseTech.Entities
{
    public class EducationModel
    {
        // Eğitim modelinin benzersiz kimlik numarası
        public int Id { get; set; }

        // Eğitim modelinin başlığı
        public string Title { get; set; } = string.Empty;

        // Eğitim modelinin açıklama metni
        public string Description { get; set; } = string.Empty;

        // Eğitim modelinde gösterilecek ikonun CSS sınıfı
        public string Icon { get; set; } = string.Empty;

        // Eğitim modelinin birinci özelliği
        public string FirstFeature { get; set; } = string.Empty;

        // Eğitim modelinin ikinci özelliği
        public string SecondFeature { get; set; } = string.Empty;

        // Eğitim modelinin üçüncü özelliği
        public string ThirdFeature { get; set; } = string.Empty;

        // Eğitim modelinin dördüncü özelliği
        public string FourthFeature { get; set; } = string.Empty;

        // Eğitim modelinin ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}