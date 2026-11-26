using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.Service;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Hizmetler bölümünü yalnızca Admin yönetebilir.
    [Authorize(Roles = "Admin")]
    public class ServiceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly ILogger<ServiceController> _logger;

        // Gerekli servisleri Dependency Injection ile alır.
        public ServiceController(
            ApplicationDbContext context,
            IImageService imageService,
            ILogger<ServiceController> logger)
        {
            _context = context;
            _imageService = imageService;
            _logger = logger;
        }

        // Hizmetler bölümünün düzenleme ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Mevcut bölüm bilgilerini getirir.
            var section = await _context.ServiceSections
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            // Hizmet kartlarını sıralı şekilde getirir.
            var cards = await _context.ServiceCards
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Take(6)
                .ToListAsync();

            var model = new ServiceViewModel();

            // Bölüm bilgilerini ViewModel'e aktarır.
            if (section != null)
            {
                model.Id = section.Id;
                model.SectionTitle = section.SectionTitle;
                model.SectionDescription = section.SectionDescription;
                model.Subtitle = section.Subtitle;
                model.Title = section.Title;
                model.Description = section.Description;
                model.ImageUrl = section.ImageUrl;
            }

            // Altı hizmet kartını ViewModel'e aktarır.
            for (int i = 0; i < 6; i++)
            {
                if (i < cards.Count)
                {
                    var card = cards[i];

                    model.Cards.Add(new ServiceCardViewModel
                    {
                        Id = card.Id,
                        Title = card.Title,
                        Description = card.Description,
                        Icon = card.Icon,
                        DisplayOrder = i + 1
                    });
                }
                else
                {
                    model.Cards.Add(new ServiceCardViewModel
                    {
                        DisplayOrder = i + 1
                    });
                }
            }

            return View(model);
        }

        // Hizmetler bölümünü ve altı hizmet kartını kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ServiceViewModel model)
        {
            // Formdan tam olarak altı kart gönderilmesini zorunlu tutar.
            if (model.Cards == null || model.Cards.Count != 6)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tam olarak 6 hizmet kartı bulunmalıdır.");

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

                // Mevcut hizmetler bölümü kaydını getirir.
                var section = await _context.ServiceSections
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync();

                // Kayıt yoksa yeni bölüm oluşturur.
                if (section == null)
                {
                    section = new ServiceSection();
                    _context.ServiceSections.Add(section);
                }

                oldImageUrl = section.ImageUrl;

                // Yeni görsel seçilmişse ImageService ile yükler.
                if (model.ImageFile != null)
                {
                    newImageUrl = await _imageService.UploadAsync(
                        model.ImageFile,
                        "services");

                    section.ImageUrl = newImageUrl;
                }

                // İlk kayıt için görsel zorunludur.
                if (string.IsNullOrWhiteSpace(section.ImageUrl))
                {
                    ModelState.AddModelError(
                        nameof(model.ImageFile),
                        "Hizmetler bölümü görseli zorunludur.");

                    model.ImageUrl = oldImageUrl;
                }
                else
                {
                    // Bölüm başlıklarını ve açıklamalarını günceller.
                    section.SectionTitle = model.SectionTitle.Trim();
                    section.SectionDescription = model.SectionDescription.Trim();
                    section.Subtitle = model.Subtitle.Trim();
                    section.Title = model.Title.Trim();
                    section.Description = model.Description.Trim();

                    // Veritabanındaki mevcut hizmet kartlarını getirir.
                    var existingCards = await _context.ServiceCards
                        .OrderBy(x => x.DisplayOrder)
                        .ThenBy(x => x.Id)
                        .ToListAsync();

                    // Formdan gelen altı hizmet kartını kaydeder.
                    for (int i = 0; i < 6; i++)
                    {
                        var cardModel = model.Cards[i];

                        ServiceCard card;

                        // Mevcut kartı kimlik numarasına göre bulur.
                        if (cardModel.Id > 0)
                        {
                            card = existingCards
                                .FirstOrDefault(x => x.Id == cardModel.Id)
                                ?? throw new InvalidOperationException(
                                    "Güncellenecek hizmet kartı bulunamadı.");
                        }
                        else
                        {
                            // Yeni kart oluşturur.
                            card = new ServiceCard();
                            _context.ServiceCards.Add(card);
                        }

                        // Kart bilgilerini günceller.
                        card.Title = cardModel.Title.Trim();
                        card.Description = cardModel.Description.Trim();
                        card.Icon = cardModel.Icon.Trim();
                        card.DisplayOrder = i + 1;
                    }

                    // Altı kart dışında kalan eski kayıtları temizler.
                    var submittedIds = model.Cards
                        .Where(x => x.Id > 0)
                        .Select(x => x.Id)
                        .ToHashSet();

                    var extraCards = existingCards
                        .Where(x => !submittedIds.Contains(x.Id))
                        .ToList();

                    _context.ServiceCards.RemoveRange(extraCards);

                    // Değişiklikleri veritabanına kaydeder.
                    await _context.SaveChangesAsync();

                    // Transaction işlemini tamamlar.
                    await transaction.CommitAsync();

                    saved = true;
                }
            }
            catch (InvalidOperationException ex)
            {
                // Görsel veya kart doğrulama hatasını gösterir.
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hataları loglar.
                _logger.LogError(
                    ex,
                    "Hizmetler bölümü kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    "Hizmetler bölümü kaydedilirken bir hata oluştu.");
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

            TempData["Success"] = "Hizmetler bölümü başarıyla kaydedildi.";

            // Formun yeniden gönderilmesini önler.
            return RedirectToAction(nameof(Index));
        }

        // Görsel silme işlemini güvenli şekilde dener.
        private async Task TryDeleteImageAsync(string imageUrl)
        {
            try
            {
                await _imageService.DeleteAsync(imageUrl);
            }
            catch (Exception ex)
            {
                // Silme hatasını loglar.
                _logger.LogWarning(
                    ex,
                    "Hizmetler bölümü görseli silinemedi: {ImageUrl}",
                    imageUrl);
            }
        }
    }
}