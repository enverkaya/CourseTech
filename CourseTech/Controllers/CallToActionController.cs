
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.CallToAction;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // CTA bölümünü yalnızca Admin yönetebilir.
    [Authorize(Roles = "Admin")]
    public class CallToActionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly ILogger<CallToActionController> _logger;

        // Gerekli servisleri Dependency Injection üzerinden alır.
        public CallToActionController(
            ApplicationDbContext context,
            IImageService imageService,
            ILogger<CallToActionController> logger)
        {
            _context = context;
            _imageService = imageService;
            _logger = logger;
        }

        // CTA bölümünün yönetim ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Veritabanındaki mevcut CTA kaydını getirir.
            var callToAction = await _context.CallToActions
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            var model = new CallToActionViewModel();

            // Kayıt bulunuyorsa bilgileri ViewModel'e aktarır.
            if (callToAction != null)
            {
                model.Id = callToAction.Id;
                model.Subtitle = callToAction.Subtitle;
                model.Title = callToAction.Title;
                model.Description = callToAction.Description;
                model.FirstTag = callToAction.FirstTag;
                model.SecondTag = callToAction.SecondTag;
                model.ThirdTag = callToAction.ThirdTag;
                model.ImageUrl = callToAction.ImageUrl;
                model.ButtonText = callToAction.ButtonText;
                model.ButtonUrl = callToAction.ButtonUrl;
            }

            return View(model);
        }

        // CTA bölümündeki değişiklikleri kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CallToActionViewModel model)
        {
            // Form doğrulamasını kontrol eder.
            if (!ModelState.IsValid)
                return View(model);

            string? newImageUrl = null;
            string? oldImageUrl = null;
            bool saved = false;

            try
            {
                // Aynı anda birden fazla CTA kaydı oluşturulmasını önler.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                // Mevcut CTA kaydını veritabanından getirir.
                var callToAction = await _context.CallToActions
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync();

                // Kayıt yoksa yeni CTA oluşturur.
                if (callToAction == null)
                {
                    callToAction = new CallToAction();
                    _context.CallToActions.Add(callToAction);
                }

                // Mevcut görselin yolunu saklar.
                oldImageUrl = callToAction.ImageUrl;

                // Yeni görsel seçilmişse sunucuya yükler.
                if (model.ImageFile != null)
                {
                    newImageUrl = await _imageService.UploadAsync(
                        model.ImageFile,
                        "calltoaction");

                    callToAction.ImageUrl = newImageUrl;
                }

                // İlk kayıt sırasında görsel yüklenmesini zorunlu tutar.
                if (string.IsNullOrWhiteSpace(callToAction.ImageUrl))
                {
                    ModelState.AddModelError(
                        nameof(model.ImageFile),
                        "CTA bölümü için görsel yüklemelisiniz.");

                    model.ImageUrl = oldImageUrl;

                    return View(model);
                }

                // Formdan gelen içerikleri günceller.
                callToAction.Subtitle = model.Subtitle.Trim();
                callToAction.Title = model.Title.Trim();
                callToAction.Description = model.Description.Trim();
                callToAction.FirstTag = model.FirstTag.Trim();
                callToAction.SecondTag = model.SecondTag.Trim();
                callToAction.ThirdTag = model.ThirdTag.Trim();
                callToAction.ButtonText = model.ButtonText.Trim();
                callToAction.ButtonUrl = model.ButtonUrl.Trim();

                // Değişiklikleri veritabanına kaydeder.
                await _context.SaveChangesAsync();

                // Transaction işlemini tamamlar.
                await transaction.CommitAsync();

                saved = true;
            }
            catch (InvalidOperationException ex)
            {
                // Görsel yükleme sırasında oluşabilecek hataları gösterir.
                _logger.LogWarning(
                    ex,
                    "CTA bölümü doğrulama hatası.");

                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hataları loglar.
                _logger.LogError(
                    ex,
                    "CTA bölümü kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    "CTA bölümü kaydedilirken bir hata oluştu.");
            }

            // Kayıt başarısızsa yeni yüklenen görseli temizler.
            if (!saved)
            {
                if (!string.IsNullOrWhiteSpace(newImageUrl))
                    await TryDeleteImageAsync(newImageUrl);

                model.ImageUrl = oldImageUrl;

                return View(model);
            }

            // Yeni görsel kaydedildiyse eski görseli siler.
            if (!string.IsNullOrWhiteSpace(newImageUrl) &&
                !string.IsNullOrWhiteSpace(oldImageUrl) &&
                newImageUrl != oldImageUrl)
            {
                await TryDeleteImageAsync(oldImageUrl);
            }

            TempData["Success"] = "CTA bölümü başarıyla kaydedildi.";

            // Sayfayı yenilerken formun tekrar gönderilmesini engeller.
            return RedirectToAction(nameof(Index));
        }

        // Görsel silme işlemini güvenli şekilde gerçekleştirir.
        private async Task TryDeleteImageAsync(string imageUrl)
        {
            try
            {
                await _imageService.DeleteAsync(imageUrl);
            }
            catch (Exception ex)
            {
                // Görsel silinemese bile kayıt işlemini geri almaz.
                _logger.LogWarning(
                    ex,
                    "CTA görseli silinemedi: {ImageUrl}",
                    imageUrl);
            }
        }
    }
}
