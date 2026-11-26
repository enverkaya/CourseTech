
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models;
using CourseTech.Models.SiteSetting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Site ayarlarının yalnızca Admin tarafından yönetilmesini sağlar.
    [Authorize(Roles = "Admin")]
    public class SiteSettingController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Veritabanı bağlantısını Dependency Injection ile alır.
        public SiteSettingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Site ayarları düzenleme ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Veritabanındaki ilk ve tek site ayarları kaydını getirir.
            var setting = await _context.SiteSettings
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            // Henüz kayıt yoksa boş ViewModel gönderir.
            if (setting == null)
            {
                return View(new SiteSettingViewModel());
            }

            // Mevcut site ayarlarını ViewModel'e aktarır.
            var model = new SiteSettingViewModel
            {
                Id = setting.Id,
                SiteName = setting.SiteName,
                Address = setting.Address,
                Email = setting.Email,
                PhoneNumber = setting.PhoneNumber,
                WorkingHours = setting.WorkingHours,

                FacebookUrl = setting.FacebookUrl,
                InstagramUrl = setting.InstagramUrl,
                YoutubeUrl = setting.YoutubeUrl,

                ContactTitle = setting.ContactTitle,
                ContactDescription = setting.ContactDescription,
                ContactInfoTitle = setting.ContactInfoTitle,
                ContactInfoDescription = setting.ContactInfoDescription,
                ContactFormTitle = setting.ContactFormTitle,
                ContactFormDescription = setting.ContactFormDescription
            };

            return View(model);
        }

        // Site ayarlarını kaydeder veya mevcut kaydı günceller.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SiteSettingViewModel model)
        {
            // Formdan gelen bilgilerin doğruluğunu kontrol eder.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Eşzamanlı kaydetme işlemlerini kontrol etmek için transaction başlatır.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            // Veritabanındaki mevcut site ayarları kaydını getirir.
            var setting = await _context.SiteSettings
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            // Henüz site ayarları kaydı yoksa oluşturur.
            if (setting == null)
            {
                setting = new CourseTech.Entities.SiteSetting();

                _context.SiteSettings.Add(setting);
            }

            // Kurum adını günceller.
            setting.SiteName = model.SiteName.Trim();

            // İletişim bilgilerini günceller.
            setting.Address = model.Address.Trim();
            setting.Email = model.Email.Trim();
            setting.PhoneNumber = model.PhoneNumber.Trim();
            setting.WorkingHours = model.WorkingHours.Trim();

            // Facebook bağlantısını günceller.
            setting.FacebookUrl = string.IsNullOrWhiteSpace(model.FacebookUrl)
                ? null
                : model.FacebookUrl.Trim();

            // Instagram bağlantısını günceller.
            setting.InstagramUrl = string.IsNullOrWhiteSpace(model.InstagramUrl)
                ? null
                : model.InstagramUrl.Trim();

            // YouTube bağlantısını günceller.
            setting.YoutubeUrl = string.IsNullOrWhiteSpace(model.YoutubeUrl)
                ? null
                : model.YoutubeUrl.Trim();

            // İletişim bölümünün ana başlık ve açıklamasını günceller.
            setting.ContactTitle = model.ContactTitle.Trim();
            setting.ContactDescription = model.ContactDescription.Trim();

            // Sol taraftaki iletişim bilgilerinin başlık ve açıklamasını günceller.
            setting.ContactInfoTitle = model.ContactInfoTitle.Trim();
            setting.ContactInfoDescription = model.ContactInfoDescription.Trim();

            // Sağ taraftaki iletişim formunun başlık ve açıklamasını günceller.
            setting.ContactFormTitle = model.ContactFormTitle.Trim();
            setting.ContactFormDescription = model.ContactFormDescription.Trim();

            // Değişiklikleri veritabanına kaydeder.
            await _context.SaveChangesAsync();

            // Transaction işlemini tamamlar.
            await transaction.CommitAsync();

            // Başarılı işlem mesajını hazırlar.
            TempData["Success"] = "Site ayarları başarıyla kaydedildi.";

            // Formun tekrar gönderilmesini önlemek için GET isteğine yönlendirir.
            return RedirectToAction(nameof(Index));
        }
    }
}
