
using CourseTech.Data;
using CourseTech.Models.About;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Hakkımızda bölümünü yalnızca Admin yönetebilir.
    [Authorize(Roles = "Admin")]
    public class AboutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly ILogger<AboutController> _logger;

        // Gerekli servisleri alır.
        public AboutController(
            ApplicationDbContext context,
            IImageService imageService,
            ILogger<AboutController> logger)
        {
            _context = context;
            _imageService = imageService;
            _logger = logger;
        }

        // Hakkımızda düzenleme ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Mevcut Hakkımızda kaydını getirir.
            var about = await _context.Abouts
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            // Bilgi kartlarını sıralı şekilde getirir.
            var cards = await _context.AboutCards
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Take(4)
                .ToListAsync();

            var model = new AboutViewModel();

            // Mevcut Hakkımızda bilgilerini ViewModel'e aktarır.
            if (about != null)
            {
                model.Id = about.Id;
                model.Title = about.Title;
                model.Subtitle = about.Subtitle;
                model.Description = about.Description;
                model.ImageUrl = about.ImageUrl;
            }

            // Mevcut kartları ViewModel'e aktarır.
            model.Cards = cards.Select(x => new AboutCardViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Icon = x.Icon,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            // Eksik kartlar için boş alan oluşturur.
            while (model.Cards.Count < 4)
            {
                model.Cards.Add(new AboutCardViewModel
                {
                    DisplayOrder = model.Cards.Count + 1
                });
            }

            return View(model);
        }

        // Hakkımızda bilgilerini ve dört bilgi kartını kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AboutViewModel model)
        {
            // Formda tam olarak dört kart bulunmasını kontrol eder.
            if (model.Cards == null || model.Cards.Count != 4)
            {
                ModelState.AddModelError(
                    nameof(model.Cards),
                    "Hakkımızda bölümünde dört bilgi kartı bulunmalıdır.");

                return View(model);
            }

            // Form doğrulamasını kontrol eder.
            if (!ModelState.IsValid)
                return View(model);

            string? newImageUrl = null;
            string? oldImageUrl = null;
            bool saved = false;

            try
            {
                // Veritabanı işlemlerini birlikte kaydetmek için transaction başlatır.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                // Mevcut Hakkımızda kaydını getirir.
                var about = await _context.Abouts
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync();

                // Kayıt yoksa ilk Hakkımızda kaydını oluşturur.
                if (about == null)
                {
                    about = new CourseTech.Entities.About();
                    _context.Abouts.Add(about);
                }

                oldImageUrl = about.ImageUrl;

                // Yeni görsel seçilmişse ImageService üzerinden yükler.
                if (model.ImageFile != null)
                {
                    newImageUrl = await _imageService.UploadAsync(
                        model.ImageFile,
                        "about");

                    about.ImageUrl = newImageUrl;
                }

                // İlk kayıtta görsel bulunmasını zorunlu tutar.
                if (string.IsNullOrWhiteSpace(about.ImageUrl))
                {
                    ModelState.AddModelError(
                        nameof(model.ImageFile),
                        "Hakkımızda görseli zorunludur.");

                    model.ImageUrl = oldImageUrl;
                    return View(model);
                }

                // Hakkımızda içeriklerini günceller.
                about.Title = model.Title.Trim();
                about.Subtitle = model.Subtitle.Trim();
                about.Description = model.Description.Trim();

                // Veritabanındaki mevcut dört kartı getirir.
                var existingCards = await _context.AboutCards
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.Id)
                    .Take(4)
                    .ToListAsync();

                // Kartların başlık, açıklama, ikon ve sıralamasını günceller.
                for (int i = 0; i < 4; i++)
                {
                    CourseTech.Entities.AboutCard card;

                    if (i < existingCards.Count)
                    {
                        card = existingCards[i];
                    }
                    else
                    {
                        card = new CourseTech.Entities.AboutCard();
                        _context.AboutCards.Add(card);
                    }

                    card.Title = model.Cards[i].Title.Trim();
                    card.Description = model.Cards[i].Description.Trim();
                    card.Icon = model.Cards[i].Icon.Trim();
                    card.DisplayOrder = i + 1;
                }

                // Hakkımızda ve kart bilgilerini kaydeder.
                await _context.SaveChangesAsync();

                // Transaction işlemini tamamlar.
                await transaction.CommitAsync();

                saved = true;
            }
            catch (InvalidOperationException ex)
            {
                // Görsel doğrulama hatasını kullanıcıya gösterir.
                ModelState.AddModelError(
                    nameof(model.ImageFile),
                    ex.Message);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hataları loglar.
                _logger.LogError(
                    ex,
                    "Hakkımızda bilgileri kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    "Hakkımızda bilgileri kaydedilirken bir hata oluştu.");
            }

            // Kayıt başarısızsa yeni yüklenen görseli temizler.
            if (!saved)
            {
                if (newImageUrl != null)
                    await TryDeleteImageAsync(newImageUrl);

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

            TempData["Success"] = "Hakkımızda bilgileri başarıyla kaydedildi.";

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
                    "Hakkımızda görseli silinemedi: {ImageUrl}",
                    imageUrl);
            }
        }
    }
}
