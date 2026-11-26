
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.Feature;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Features bölümünü yalnızca Admin yönetebilir.
    [Authorize(Roles = "Admin")]
    public class FeatureController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly ILogger<FeatureController> _logger;

        // Features bölümünde toplam 6 özellik kartı bulunur.
        private const int CardCount = 6;

        // Gerekli servisleri alır.
        public FeatureController(
            ApplicationDbContext context,
            IImageService imageService,
            ILogger<FeatureController> logger)
        {
            _context = context;
            _imageService = imageService;
            _logger = logger;
        }

        // Features düzenleme ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Mevcut bölüm bilgilerini getirir.
            var section = await _context.FeatureSections
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            // Mevcut 6 özellik kartını sıralı şekilde getirir.
            var cards = await _context.FeatureCards
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Take(CardCount)
                .ToListAsync();

            var model = new FeatureViewModel();

            // Bölüm bilgilerini ViewModel'e aktarır.
            if (section != null)
            {
                model.Id = section.Id;
                model.SectionTitle = section.SectionTitle;
                model.SectionDescription = section.SectionDescription;
                model.Title = section.Title;
                model.Description = section.Description;
                model.ImageUrl = section.ImageUrl;
            }

            // Mevcut kart bilgilerini ViewModel'e aktarır.
            model.Cards = cards.Select(x => new FeatureCardViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Icon = x.Icon,
                FirstTag = x.FirstTag,
                SecondTag = x.SecondTag,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            // Eksik kartlar için boş giriş alanları oluşturur.
            while (model.Cards.Count < CardCount)
            {
                model.Cards.Add(new FeatureCardViewModel
                {
                    DisplayOrder = model.Cards.Count + 1
                });
            }

            return View(model);
        }

        // Features bölümünü ve 6 özellik kartını kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FeatureViewModel model)
        {
            // Formda tam olarak 6 kart bulunmasını kontrol eder.
            if (model.Cards == null || model.Cards.Count != CardCount)
            {
                ModelState.AddModelError(
                    nameof(model.Cards),
                    "Features bölümünde tam olarak 6 özellik kartı bulunmalıdır.");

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
                // Veritabanı işlemleri için transaction başlatır.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                // Mevcut Features kaydını getirir.
                var section = await _context.FeatureSections
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync();

                // Kayıt yoksa ilk Features kaydını oluşturur.
                if (section == null)
                {
                    section = new FeatureSection();
                    _context.FeatureSections.Add(section);
                }

                // Eski görselin yolunu saklar.
                oldImageUrl = section.ImageUrl;

                // Yeni görsel seçilmişse ImageService üzerinden yükler.
                if (model.ImageFile != null)
                {
                    newImageUrl = await _imageService.UploadAsync(
                        model.ImageFile,
                        "features");

                    section.ImageUrl = newImageUrl;
                }

                // İlk kayıt sırasında görsel bulunmasını zorunlu tutar.
                if (string.IsNullOrWhiteSpace(section.ImageUrl))
                {
                    ModelState.AddModelError(
                        nameof(model.ImageFile),
                        "Features görseli zorunludur.");

                    model.ImageUrl = oldImageUrl;
                    return View(model);
                }

                // Bölüm başlık ve açıklamalarını günceller.
                section.SectionTitle = model.SectionTitle.Trim();
                section.SectionDescription = model.SectionDescription.Trim();
                section.Title = model.Title.Trim();
                section.Description = model.Description.Trim();

                // Mevcut özellik kartlarını veritabanından getirir.
                var existingCards = await _context.FeatureCards
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.Id)
                    .Take(CardCount)
                    .ToListAsync();

                // Altı özellik kartını oluşturur veya günceller.
                for (int i = 0; i < CardCount; i++)
                {
                    var cardModel = model.Cards[i];

                    FeatureCard card;

                    // Bu sırada mevcut kart varsa onu günceller.
                    if (i < existingCards.Count)
                    {
                        card = existingCards[i];
                    }
                    else
                    {
                        // Eksik kartlar için yeni kayıt oluşturur.
                        card = new FeatureCard();
                        _context.FeatureCards.Add(card);
                    }

                    // Kartın başlık, açıklama ve ikonunu günceller.
                    card.Title = cardModel.Title.Trim();
                    card.Description = cardModel.Description.Trim();
                    card.Icon = cardModel.Icon.Trim();

                    // Birinci küçük etiketi günceller.
                    card.FirstTag = string.IsNullOrWhiteSpace(cardModel.FirstTag)
                        ? string.Empty
                        : cardModel.FirstTag.Trim();

                    // İkinci küçük etiketi günceller.
                    card.SecondTag = string.IsNullOrWhiteSpace(cardModel.SecondTag)
                        ? string.Empty
                        : cardModel.SecondTag.Trim();

                    // Kartın ekrandaki sırasını belirler.
                    card.DisplayOrder = i + 1;
                }

                // Bölüm ve kart bilgilerini veritabanına kaydeder.
                await _context.SaveChangesAsync();

                // Transaction işlemini tamamlar.
                await transaction.CommitAsync();

                saved = true;
            }
            catch (InvalidOperationException ex)
            {
                // Görsel veya kayıt doğrulama hatasını gösterir.
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hataları loglar.
                _logger.LogError(
                    ex,
                    "Features bilgileri kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    "Features bilgileri kaydedilirken bir hata oluştu.");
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

            // Başarılı işlem mesajını gösterir.
            TempData["Success"] = "Features bilgileri başarıyla kaydedildi.";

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
                // Görsel silinemediğinde hatayı loglar.
                _logger.LogWarning(
                    ex,
                    "Features görseli silinemedi: {ImageUrl}",
                    imageUrl);
            }
        }
    }
}
