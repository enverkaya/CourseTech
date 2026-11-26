
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.EducationProgram;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CourseTech.Controllers
{
    // Eğitim programlarını yalnızca Admin yönetebilir.
    [Authorize(Roles = "Admin,Manager")]
    public class EducationProgramController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly ILogger<EducationProgramController> _logger;

        // Web sitesinde toplam dört eğitim programı bulunur.
        private const int ProgramCount = 4;

        // Gerekli servisleri Dependency Injection üzerinden alır.
        public EducationProgramController(
            ApplicationDbContext context,
            IImageService imageService,
            ILogger<EducationProgramController> logger)
        {
            _context = context;
            _imageService = imageService;
            _logger = logger;
        }

        // Eğitim programlarının düzenleme ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Mevcut eğitim programlarını sıralı şekilde getirir.
            var programs = await _context.EducationPrograms
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Take(ProgramCount)
                .ToListAsync();

            var model = new EducationProgramIndexViewModel
            {
                Programs = programs.Select(x => new EducationProgramViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Icon = x.Icon,
                    ShortDescription = x.ShortDescription,
                    Title = x.Title,
                    Description = x.Description,
                    FirstItem = x.FirstItem,
                    SecondItem = x.SecondItem,
                    ThirdItem = x.ThirdItem,
                    FourthItem = x.FourthItem,
                    ImageUrl = x.ImageUrl,
                    DisplayOrder = x.DisplayOrder
                }).ToList()
            };

            // Eksik programlar için boş form alanları oluşturur.
            while (model.Programs.Count < ProgramCount)
            {
                model.Programs.Add(new EducationProgramViewModel
                {
                    DisplayOrder = model.Programs.Count + 1
                });
            }

            return View(model);
        }

        // Dört eğitim programını kaydeder veya günceller.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            EducationProgramIndexViewModel model)
        {
            // Formdan tam olarak dört program gelmesini kontrol eder.
            if (model.Programs == null ||
                model.Programs.Count != ProgramCount)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tam olarak dört eğitim programı bulunmalıdır.");

                return View(model);
            }

            // Program sıralarının 1, 2, 3 ve 4 olmasını kontrol eder.
            var orders = model.Programs
                .Select(x => x.DisplayOrder)
                .OrderBy(x => x)
                .ToArray();

            if (!orders.SequenceEqual(new[] { 1, 2, 3, 4 }))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Program sıraları 1, 2, 3 ve 4 olmalıdır.");
            }

            // Form doğrulamasını kontrol eder.
            if (!ModelState.IsValid)
                return View(model);

            // Yeni yüklenen görselleri ve eski görselleri saklar.
            var newImageUrls = new List<string>();
            var oldImageUrls = new List<string>();

            bool saved = false;

            try
            {
                // Eşzamanlı kayıt işlemleri için transaction başlatır.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                // Veritabanındaki mevcut programları getirir.
                var existingPrograms = await _context.EducationPrograms
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.Id)
                    .ToListAsync();

                // Sistemde dört programdan fazla kayıt varsa işlemi durdurur.
                if (existingPrograms.Count > ProgramCount)
                {
                    throw new InvalidOperationException(
                        "Veritabanında dört eğitim programından fazla kayıt bulunuyor.");
                }

                // Formdaki programları sırayla işler.
                for (int i = 0; i < ProgramCount; i++)
                {
                    var programModel = model.Programs[i];

                    EducationProgram program;

                    // Mevcut kayıt varsa kimlik numarasına göre bulur.
                    if (programModel.Id > 0)
                    {
                        program = existingPrograms.FirstOrDefault(
                            x => x.Id == programModel.Id)
                            ?? throw new InvalidOperationException(
                                "Güncellenecek eğitim programı bulunamadı.");
                    }
                    else
                    {
                        // Yeni kayıt yalnızca boş sıraya eklenebilir.
                        if (existingPrograms.Any(
                            x => x.DisplayOrder == programModel.DisplayOrder))
                        {
                            throw new InvalidOperationException(
                                "Bu sıraya ait eğitim programı zaten mevcut.");
                        }

                        program = new EducationProgram();
                        _context.EducationPrograms.Add(program);
                    }

                    // Yeni görsel seçilmişse ImageService üzerinden yükler.
                    if (programModel.ImageFile != null)
                    {
                        var imageUrl = await _imageService.UploadAsync(
                            programModel.ImageFile,
                            "educationprograms");

                        newImageUrls.Add(imageUrl);

                        // Mevcut görsel varsa daha sonra silmek üzere saklar.
                        if (!string.IsNullOrWhiteSpace(program.ImageUrl))
                        {
                            oldImageUrls.Add(program.ImageUrl);
                        }

                        program.ImageUrl = imageUrl;
                    }

                    // Her eğitim programının görseli bulunmalıdır.
                    if (string.IsNullOrWhiteSpace(program.ImageUrl))
                    {
                        throw new InvalidOperationException(
                            $"{i + 1}. eğitim programı için görsel seçmelisiniz.");
                    }

                    // Eğitim programının sekme bilgilerini günceller.
                    program.Name = programModel.Name.Trim();
                    program.Icon = programModel.Icon.Trim();
                    program.ShortDescription =
                        programModel.ShortDescription.Trim();

                    // Eğitim programının ana içeriklerini günceller.
                    program.Title = programModel.Title.Trim();
                    program.Description = programModel.Description.Trim();

                    // Eğitim programının dört maddesini günceller.
                    program.FirstItem = programModel.FirstItem.Trim();
                    program.SecondItem = programModel.SecondItem.Trim();
                    program.ThirdItem = programModel.ThirdItem.Trim();
                    program.FourthItem = programModel.FourthItem.Trim();

                    // Programın ekrandaki sırasını belirler.
                    program.DisplayOrder = programModel.DisplayOrder;
                }

                // Tüm programları veritabanına kaydeder.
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
                // Beklenmeyen hatayı loglar.
                _logger.LogError(
                    ex,
                    "Eğitim programları kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    "Eğitim programları kaydedilirken bir hata oluştu.");
            }

            // Kayıt başarısızsa yeni yüklenen görselleri temizler.
            if (!saved)
            {
                foreach (var imageUrl in newImageUrls)
                {
                    await TryDeleteImageAsync(imageUrl);
                }

                // Mevcut görsellerin yollarını yeniden yükler.
                var currentImages = await _context.EducationPrograms
                    .AsNoTracking()
                    .Select(x => new { x.Id, x.ImageUrl })
                    .ToListAsync();

                foreach (var programModel in model.Programs)
                {
                    programModel.ImageUrl = currentImages
                        .FirstOrDefault(x => x.Id == programModel.Id)
                        ?.ImageUrl ?? string.Empty;
                }

                return View(model);
            }

            // Başarıyla değiştirilen eski görselleri temizler.
            foreach (var imageUrl in oldImageUrls.Distinct())
            {
                await TryDeleteImageAsync(imageUrl);
            }

            // Başarılı işlem mesajını gösterir.
            TempData["Success"] =
                "Eğitim programları başarıyla kaydedildi.";

            // Formun yeniden gönderilmesini önlemek için GET isteğine yönlendirir.
            return RedirectToAction(nameof(Index));
        }

        // Görselleri güvenli şekilde silmeyi dener.
        private async Task TryDeleteImageAsync(string imageUrl)
        {
            try
            {
                await _imageService.DeleteAsync(imageUrl);
            }
            catch (Exception ex)
            {
                // Silme başarısız olursa hatayı loglar.
                _logger.LogWarning(
                    ex,
                    "Eğitim programı görseli silinemedi: {ImageUrl}",
                    imageUrl);
            }
        }
    }
}
