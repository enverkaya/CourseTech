
using CourseTech.Entities;

namespace CourseTech.ViewModels
{
    public class WebIndexViewModel
    {
        // Anasayfa slider
        public List<HomeSlider> HomeSliders { get; set; } = new();

        // Hakkımızda
        public List<About> Abouts { get; set; } = new();
        public List<AboutCard> AboutCards { get; set; } = new();

        // Özellikler
        public List<FeatureSection> FeatureSections { get; set; } = new();
        public List<FeatureCard> FeatureCards { get; set; } = new();

        // Eğitim programları
        public List<EducationProgram> EducationPrograms { get; set; } = new();

        // Hizmetler
        public List<ServiceSection> ServiceSections { get; set; } = new();
        public List<ServiceCard> ServiceCards { get; set; } = new();

        // Çağrı ve yönlendirme
        public List<CallToAction> CallToActions { get; set; } = new();

        // Eğitim modelleri
        public List<EducationModel> EducationModels { get; set; } = new();

        // Sıkça sorulan sorular
        public List<FrequentlyAskedQuestion> FrequentlyAskedQuestions { get; set; } = new();
        public List<FaqSection> FaqSections { get; set; } = new();

        // Öğretmenler
        public List<Teacher> Teachers { get; set; } = new();

        // Site genel ayarları
        public SiteSetting? SiteSettings { get; set; }
    }
}
