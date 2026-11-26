
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace CourseTech.Controllers
{
    public class WebController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WebController> _logger;

        // Veritabanı ve log servislerini Controller'a aktarır.
        public WebController(
            ApplicationDbContext context,
            ILogger<WebController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Web/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Web sitesinin bütün içeriklerini tek modelde toplar.
            var model = new WebIndexViewModel
            {
                // Anasayfa slider
                HomeSliders = await _context.HomeSliders
                    .AsNoTracking()
                    .ToListAsync(),

                // Hakkımızda
                Abouts = await _context.Abouts
                    .AsNoTracking()
                    .ToListAsync(),

                AboutCards = await _context.AboutCards
                    .AsNoTracking()
                    .ToListAsync(),

                // Özellikler
                FeatureSections = await _context.FeatureSections
                    .AsNoTracking()
                    .ToListAsync(),

                FeatureCards = await _context.FeatureCards
                    .AsNoTracking()
                    .ToListAsync(),

                // Eğitim programları
                EducationPrograms = await _context.EducationPrograms
                    .AsNoTracking()
                    .ToListAsync(),

                // Hizmetler
                ServiceSections = await _context.ServiceSections
                    .AsNoTracking()
                    .ToListAsync(),

                ServiceCards = await _context.ServiceCards
                    .AsNoTracking()
                    .ToListAsync(),

                // Çağrı ve yönlendirme
                CallToActions = await _context.CallToActions
                    .AsNoTracking()
                    .ToListAsync(),

                // Eğitim modelleri
                EducationModels = await _context.EducationModels
                    .AsNoTracking()
                    .ToListAsync(),

                // Sıkça sorulan sorular
                FrequentlyAskedQuestions = await _context.FrequentlyAskedQuestions
                    .AsNoTracking()
                    .ToListAsync(),

                FaqSections = await _context.FaqSections
                    .AsNoTracking()
                    .ToListAsync(),

                // Öğretmenler
                Teachers = await _context.Teachers
                    .AsNoTracking()
                    .ToListAsync(),

                // Site genel ayarları
                SiteSettings = await _context.SiteSettings
               .AsNoTracking()
               .OrderBy(x => x.Id)
               .FirstOrDefaultAsync()
            };

            // Verileri Index.cshtml dosyasına gönderir.
            return View(model);
        }

        // POST: /Web/SendMessage
        // İletişim formundan gelen mesajı veritabanına kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("contact-form")]
        public async Task<IActionResult> SendMessage(
            [FromForm] string? FullName,
            [FromForm] string? Email,
            [FromForm] string? PhoneNumber,
            [FromForm] string? Subject,
            [FromForm] string? Message)
        {
            // Gelen verileri temizler.
            FullName = FullName?.Trim();
            Email = Email?.Trim();
            PhoneNumber = PhoneNumber?.Trim();
            Subject = Subject?.Trim();
            Message = Message?.Trim();

            // Zorunlu alanları kontrol eder.
            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Subject) ||
                string.IsNullOrWhiteSpace(Message))
            {
                TempData["Error"] = "Lütfen zorunlu alanları doldurunuz.";

                return Redirect("/Web/Index#contact");
            }

            // Ad soyad uzunluğunu kontrol eder.
            if (FullName.Length > 150)
            {
                TempData["Error"] = "Ad soyad en fazla 150 karakter olabilir.";

                return Redirect("/Web/Index#contact");
            }

            // E-posta uzunluğunu kontrol eder.
            if (Email.Length > 254)
            {
                TempData["Error"] = "E-posta adresi çok uzun.";

                return Redirect("/Web/Index#contact");
            }

            // E-posta biçimini kontrol eder.
            try
            {
                var mailAddress = new MailAddress(Email);

                if (!string.Equals(
                    mailAddress.Address,
                    Email,
                    StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Error"] = "Geçerli bir e-posta adresi giriniz.";

                    return Redirect("/Web/Index#contact");
                }
            }
            catch (FormatException)
            {
                TempData["Error"] = "Geçerli bir e-posta adresi giriniz.";

                return Redirect("/Web/Index#contact");
            }

            // Telefon numarası uzunluğunu kontrol eder.
            if (PhoneNumber?.Length > 20)
            {
                TempData["Error"] = "Telefon numarası en fazla 20 karakter olabilir.";

                return Redirect("/Web/Index#contact");
            }

            // Konu uzunluğunu kontrol eder.
            if (Subject.Length > 200)
            {
                TempData["Error"] = "Mesaj konusu en fazla 200 karakter olabilir.";

                return Redirect("/Web/Index#contact");
            }

            // Mesaj uzunluğunu kontrol eder.
            if (Message.Length > 2000)
            {
                TempData["Error"] = "Mesaj en fazla 2000 karakter olabilir.";

                return Redirect("/Web/Index#contact");
            }

            try
            {
                // Yeni iletişim mesajını oluşturur.
                var contactMessage = new ContactMessage
                {
                    FullName = FullName,
                    Email = Email,
                    PhoneNumber = PhoneNumber ?? string.Empty,
                    Subject = Subject,
                    Message = Message,

                    // Yeni mesaj okunmamış olarak kaydedilir.
                    IsRead = false,

                    // Mesaj henüz cevaplanmamıştır.
                    IsReplied = false,

                    // Cevap gönderim durumu başlangıç değeridir.
                    ReplyStatus = "NotStarted",

                    // Oluşturulma tarihini UTC olarak kaydeder.
                    CreatedDate = DateTime.UtcNow
                };

                // Mesajı veritabanına ekler.
                await _context.ContactMessages.AddAsync(contactMessage);

                // Veritabanına kaydeder.
                await _context.SaveChangesAsync();

                // Başarılı işlem mesajı.
                TempData["Success"] =
                    "Mesajınız başarıyla gönderildi. Bizimle iletişime geçtiğiniz için teşekkür ederiz.";

                return Redirect("/Web/Index#contact");
            }
            catch (Exception ex)
            {
                // Oluşan hatayı loglara kaydeder.
                _logger.LogError(
                    ex,
                    "İletişim mesajı kaydedilemedi.");

                TempData["Error"] =
                    "Mesajınız gönderilemedi. Lütfen daha sonra tekrar deneyiniz.";

                return Redirect("/Web/Index#contact");
            }
        }

    }
}
