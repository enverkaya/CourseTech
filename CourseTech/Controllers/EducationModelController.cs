
using CourseTech.Data;
using CourseTech.Models.EducationModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CourseTech.Controllers
{
    // Eğitim modellerini yalnızca Admin yönetebilir.
    [Authorize(Roles = "Admin")]
    public class EducationModelController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EducationModelController> _logger;

        // Veritabanı ve loglama servislerini alır.
        public EducationModelController(
            ApplicationDbContext context,
            ILogger<EducationModelController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Eğitim modellerinin yönetim ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Mevcut eğitim modellerini sırasıyla getirir.
            var educationModels = await _context.EducationModels
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Take(4)
                .ToListAsync();

            var model = new EducationModelViewModel();

            // Ekranda her zaman dört kart bulunmasını sağlar.
            for (int i = 0; i < 4; i++)
            {
                if (i < educationModels.Count)
                {
                    var educationModel = educationModels[i];

                    model.Cards.Add(new EducationModelCardViewModel
                    {
                        Id = educationModel.Id,
                        Title = educationModel.Title,
                        Description = educationModel.Description,
                        Icon = educationModel.Icon,
                        FirstFeature = educationModel.FirstFeature,
                        SecondFeature = educationModel.SecondFeature,
                        ThirdFeature = educationModel.ThirdFeature,
                        FourthFeature = educationModel.FourthFeature,
                        DisplayOrder = i + 1
                    });
                }
                else
                {
                    // Eksik kartlar için boş alan oluşturur.
                    model.Cards.Add(new EducationModelCardViewModel
                    {
                        DisplayOrder = i + 1
                    });
                }
            }

            return View(model);
        }

        // Dört eğitim modelini birlikte kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(EducationModelViewModel model)
        {
            // Tam olarak dört kart gönderilmesini zorunlu tutar.
            if (model.Cards == null || model.Cards.Count != 4)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tam olarak 4 eğitim modeli bulunmalıdır.");

                return View(model);
            }

            // Aynı kart kimliğinin birden fazla gönderilmesini engeller.
            var submittedIds = model.Cards
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToList();

            if (submittedIds.Count != submittedIds.Distinct().Count())
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Aynı eğitim modeli birden fazla gönderilemez.");
            }

            // Form doğrulamasını kontrol eder.
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                // Dört kartın tek işlemde kaydedilmesini sağlar.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                // Veritabanındaki bütün eğitim modellerini getirir.
                var existingModels = await _context.EducationModels
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.Id)
                    .ToListAsync();

                // Formdaki her kartı sırayla işler.
                for (int i = 0; i < model.Cards.Count; i++)
                {
                    var cardModel = model.Cards[i];

                    CourseTech.Entities.EducationModel educationModel;

                    if (cardModel.Id > 0)
                    {
                        // Mevcut kartı kimlik numarasına göre bulur.
                        educationModel = existingModels
                            .FirstOrDefault(x => x.Id == cardModel.Id)
                            ?? throw new InvalidOperationException(
                                "Güncellenecek eğitim modeli bulunamadı.");
                    }
                    else
                    {
                        // Yeni eğitim modeli kaydı oluşturur.
                        educationModel = new CourseTech.Entities.EducationModel();

                        _context.EducationModels.Add(educationModel);
                    }

                    // Eğitim modelinin bilgilerini günceller.
                    educationModel.Title = cardModel.Title.Trim();
                    educationModel.Description = cardModel.Description.Trim();
                    educationModel.Icon = cardModel.Icon.Trim();

                    educationModel.FirstFeature = cardModel.FirstFeature.Trim();
                    educationModel.SecondFeature = cardModel.SecondFeature.Trim();
                    educationModel.ThirdFeature = cardModel.ThirdFeature.Trim();
                    educationModel.FourthFeature = cardModel.FourthFeature.Trim();

                    // Kartların sırasını formdaki konumuna göre belirler.
                    educationModel.DisplayOrder = i + 1;
                }

                // Formda bulunmayan eski kartları temizler.
                var extraModels = existingModels
                    .Where(x => !submittedIds.Contains(x.Id))
                    .ToList();

                _context.EducationModels.RemoveRange(extraModels);

                // Bütün değişiklikleri kaydeder.
                await _context.SaveChangesAsync();

                // İşlemi tamamlar.
                await transaction.CommitAsync();

                TempData["Success"] =
                    "Eğitim modelleri başarıyla kaydedildi.";

                // Formun tekrar gönderilmesini önler.
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                // Mevcut olmayan kart kimliklerini bildirir.
                _logger.LogWarning(
                    ex,
                    "Eğitim modeli güncelleme hatası.");

                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                // Beklenmeyen veritabanı hatalarını loglar.
                _logger.LogError(
                    ex,
                    "Eğitim modelleri kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    "Eğitim modelleri kaydedilirken bir hata oluştu.");
            }

            return View(model);
        }
    }
}
