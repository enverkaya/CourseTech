
using CourseTech.Data;
using CourseTech.Models.HomeSlider;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // HomeSlider yönetimine yalnızca Admin erişebilir.
    [Authorize(Roles = "Admin")]
    public class HomeSliderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly ILogger<HomeSliderController> _logger;

        // Gerekli servisleri alır.
        public HomeSliderController(
            ApplicationDbContext context,
            IImageService imageService,
            ILogger<HomeSliderController> logger)
        {
            _context = context;
            _imageService = imageService;
            _logger = logger;
        }

        // HomeSlider düzenleme ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Mevcut HomeSlider kaydını getirir.
            var slider = await _context.HomeSliders
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            if (slider == null)
                return View(new HomeSliderViewModel());

            // Kayıt bilgilerini ViewModel'e aktarır.
            var model = new HomeSliderViewModel
            {
                Id = slider.Id,
                Title = slider.Title,
                Subtitle = slider.Subtitle,
                Description = slider.Description,
                ImageUrl = slider.ImageUrl,
                ButtonText = slider.ButtonText,
                ButtonUrl = slider.ButtonUrl,
                SecondButtonText = slider.SecondButtonText,
                SecondButtonUrl = slider.SecondButtonUrl,
                FirstCardTitle = slider.FirstCardTitle,
                FirstCardDescription = slider.FirstCardDescription,
                FirstCardIcon = slider.FirstCardIcon,
                SecondCardTitle = slider.SecondCardTitle,
                SecondCardDescription = slider.SecondCardDescription,
                SecondCardIcon = slider.SecondCardIcon
            };

            return View(model);
        }

        // HomeSlider bilgilerini kaydeder veya günceller.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(HomeSliderViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string? newImageUrl = null;
            string? oldImageUrl = null;

            try
            {
                // Mevcut kaydı getirir, yoksa yeni kayıt oluşturur.
                var slider = await _context.HomeSliders
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync();

                if (slider == null)
                {
                    slider = new CourseTech.Entities.HomeSlider();
                    _context.HomeSliders.Add(slider);
                }

                oldImageUrl = slider.ImageUrl;

                // Yeni görsel seçilmişse ImageService üzerinden yükler.
                if (model.ImageFile != null)
                {
                    newImageUrl = await _imageService.UploadAsync(
                        model.ImageFile,
                        "homeslider");

                    slider.ImageUrl = newImageUrl;
                }

                // Hero içeriğini günceller.
                slider.Title = model.Title.Trim();
                slider.Subtitle = model.Subtitle.Trim();
                slider.Description = model.Description.Trim();

                // Buton bilgilerini günceller.
                slider.ButtonText = model.ButtonText.Trim();
                slider.ButtonUrl = model.ButtonUrl.Trim();

                slider.SecondButtonText =
                    string.IsNullOrWhiteSpace(model.SecondButtonText)
                        ? null
                        : model.SecondButtonText.Trim();

                slider.SecondButtonUrl =
                    string.IsNullOrWhiteSpace(model.SecondButtonUrl)
                        ? null
                        : model.SecondButtonUrl.Trim();

                // Birinci bilgi kartını günceller.
                slider.FirstCardTitle =
                    string.IsNullOrWhiteSpace(model.FirstCardTitle)
                        ? null
                        : model.FirstCardTitle.Trim();

                slider.FirstCardDescription =
                    string.IsNullOrWhiteSpace(model.FirstCardDescription)
                        ? null
                        : model.FirstCardDescription.Trim();

                slider.FirstCardIcon =
                    string.IsNullOrWhiteSpace(model.FirstCardIcon)
                        ? null
                        : model.FirstCardIcon.Trim();

                // İkinci bilgi kartını günceller.
                slider.SecondCardTitle =
                    string.IsNullOrWhiteSpace(model.SecondCardTitle)
                        ? null
                        : model.SecondCardTitle.Trim();

                slider.SecondCardDescription =
                    string.IsNullOrWhiteSpace(model.SecondCardDescription)
                        ? null
                        : model.SecondCardDescription.Trim();

                slider.SecondCardIcon =
                    string.IsNullOrWhiteSpace(model.SecondCardIcon)
                        ? null
                        : model.SecondCardIcon.Trim();

                // Değişiklikleri veritabanına kaydeder.
                await _context.SaveChangesAsync();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);

                if (newImageUrl != null)
                    await TryDeleteImageAsync(newImageUrl);

                model.ImageUrl = oldImageUrl;
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HomeSlider kaydedilirken hata oluştu.");

                if (newImageUrl != null)
                    await TryDeleteImageAsync(newImageUrl);

                ModelState.AddModelError(
                    string.Empty,
                    "HomeSlider kaydedilirken bir hata oluştu.");

                model.ImageUrl = oldImageUrl;
                return View(model);
            }

            // Yeni görsel kaydedildiyse eski görseli siler.
            if (newImageUrl != null &&
                !string.IsNullOrWhiteSpace(oldImageUrl) &&
                oldImageUrl != newImageUrl)
            {
                await TryDeleteImageAsync(oldImageUrl);
            }

            TempData["Success"] = "HomeSlider başarıyla kaydedildi.";

            return RedirectToAction(nameof(Index));
        }

        // Görsel silme sırasında oluşan hataları loglar.
        private async Task TryDeleteImageAsync(string imageUrl)
        {
            try
            {
                await _imageService.DeleteAsync(imageUrl);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "HomeSlider görseli silinemedi: {ImageUrl}",
                    imageUrl);
            }
        }
    }
}
