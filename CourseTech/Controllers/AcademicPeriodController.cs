using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.AcademicPeriod;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CourseTech.Controllers
{
    // Eğitim dönemlerinin yönetimini gerçekleştirir.
    [Authorize(Roles = "Admin,Manager")]
    public class AcademicPeriodController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcademicPeriodController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Tüm eğitim dönemlerini listeler.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var periods = await _context.AcademicPeriods
                .AsNoTracking()
                .OrderByDescending(p => p.IsActive)
                .ThenByDescending(p => p.StartDate)
                .ToListAsync();

            return View(periods);
        }

        // Eğitim döneminin detaylarını gösterir.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // Ayrıntı ve sayaçlar tek SQL sorgusunda aynı döneme göre okunur.
            var summary = await _context.AcademicPeriods
                .AsNoTracking()
                .Where(period => period.Id == id)
                .Select(period => new
                {
                    Period = period,
                    StudentCount = _context.Students.Count(s => s.AcademicPeriodId == period.Id),
                    ClassroomCount = _context.Classrooms.Count(c => c.AcademicPeriodId == period.Id),
                    PaymentPlanCount = _context.StudentPaymentPlans.Count(p => p.AcademicPeriodId == period.Id),
                    PaymentCount = _context.Payments.Count(p => p.AcademicPeriodId == period.Id),
                    TotalPaidAmount = _context.Payments
                        .Where(p => p.AcademicPeriodId == period.Id && !p.IsCancelled)
                        .Sum(p => (decimal?)p.Amount) ?? 0m
                })
                .SingleOrDefaultAsync(HttpContext.RequestAborted);

            if (summary == null)
                return NotFound();

            ViewBag.StudentCount = summary.StudentCount;
            ViewBag.ClassroomCount = summary.ClassroomCount;
            ViewBag.PaymentPlanCount = summary.PaymentPlanCount;
            ViewBag.PaymentCount = summary.PaymentCount;
            ViewBag.TotalPaidAmount = summary.TotalPaidAmount;

            return View(summary.Period);
        }

        // Yeni eğitim dönemi oluşturma ekranını açar.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new AcademicPeriodViewModel());
        }

        // Yeni eğitim dönemini kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            AcademicPeriodViewModel model)
        {
            // Dönem bilgilerini doğrular.
            await ValidatePeriodAsync(model);

            if (!ModelState.IsValid)
                return View(model);

            // Yeni eğitim dönemini oluşturur.
            var period = new AcademicPeriod
            {
                Name = model.Name.Trim(),
                StartDate = model.StartDate.Date,
                EndDate = model.EndDate.Date,

                // Yeni dönem otomatik olarak aktif edilmez.
                IsActive = false
            };

            _context.AcademicPeriods.Add(period);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Eğitim dönemi kaydedilemedi. Dönem bilgilerini kontrol ediniz.");

                return View(model);
            }

            TempData["Success"] =
                "Eğitim dönemi başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }

        // Eğitim dönemi düzenleme ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var period = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (period == null)
                return NotFound();

            var model = new AcademicPeriodViewModel
            {
                Id = period.Id,
                Name = period.Name,
                StartDate = period.StartDate,
                EndDate = period.EndDate
            };

            return View(model);
        }

        // Eğitim dönemi bilgilerini günceller.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            AcademicPeriodViewModel model)
        {
            // Gönderilen kimlik bilgilerini kontrol eder.
            if (id != model.Id)
                return BadRequest();

            var period = await _context.AcademicPeriods
                .FirstOrDefaultAsync(p => p.Id == id);

            if (period == null)
                return NotFound();

            // Dönem bilgilerini doğrular.
            await ValidatePeriodAsync(model, id);

            if (!ModelState.IsValid)
                return View(model);

            // Eğitim dönemi bilgilerini günceller.
            period.Name = model.Name.Trim();
            period.StartDate = model.StartDate.Date;
            period.EndDate = model.EndDate.Date;

            // Aktiflik durumu bu işlemde değiştirilmez.

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Eğitim dönemi güncellenemedi.");

                return View(model);
            }

            TempData["Success"] =
                "Eğitim dönemi başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Seçilen eğitim dönemini aktif hale getirir.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(int id)
        {
            try
            {
                return await ActivatePeriodAsync(id);
            }
            catch (Exception exception) when (
                exception is DbUpdateException or SqlException { Number: 1205 })
            {
                // İşlem geri alındıktan sonra liste, veritabanındaki geçerli dönemi gösterir.
                TempData["Error"] = "Aktif eğitim dönemi değiştirilemedi. Listeyi kontrol edip tekrar deneyiniz.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<IActionResult> ActivatePeriodAsync(int id)
        {
            // Aynı anda birden fazla dönemin aktif edilmesini engellemek
            // için işlem transaction içerisinde gerçekleştirilir.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var period = await _context.AcademicPeriods
                .FirstOrDefaultAsync(p => p.Id == id);

            if (period == null)
            {
                await transaction.RollbackAsync();

                return NotFound();
            }

            // Seçilen dönem zaten aktifse değişiklik yapılmaz.
            if (period.IsActive)
            {
                await transaction.CommitAsync();

                TempData["Success"] =
                    "Seçilen eğitim dönemi zaten aktif.";

                return RedirectToAction(nameof(Index));
            }

            // Mevcut aktif dönemleri getirir.
            var activePeriods = await _context.AcademicPeriods
                .Where(p => p.IsActive)
                .ToListAsync();

            // Önce mevcut aktif dönemleri pasifleştirir.
            foreach (var activePeriod in activePeriods)
            {
                activePeriod.IsActive = false;
            }

            // Benzersiz aktif dönem indeksinin ihlal edilmemesi
            // için önce pasifleştirme işlemini kaydeder.
            await _context.SaveChangesAsync();

            // Seçilen dönemi aktif hale getirir.
            period.IsActive = true;

            await _context.SaveChangesAsync();

            // Her iki işlem başarılıysa transaction tamamlanır.
            await transaction.CommitAsync();

            TempData["Success"] =
                $"{period.Name} eğitim dönemi aktif hale getirildi.";

            return RedirectToAction(nameof(Index));
        }

        // Eğitim döneminin silinmesini gerçekleştirir.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var period = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (period == null)
                return NotFound();

            // Aktif eğitim döneminin silinmesini engeller.
            if (period.IsActive)
            {
                TempData["Error"] =
                    "Aktif eğitim dönemi silinemez.";

                return RedirectToAction(nameof(Index));
            }

            // Döneme bağlı öğrenci kayıtlarını kontrol eder.
            var hasStudents = await _context.Students
                .AnyAsync(s => s.AcademicPeriodId == id);

            // Döneme bağlı sınıf kayıtlarını kontrol eder.
            var hasClassrooms = await _context.Classrooms
                .AnyAsync(c => c.AcademicPeriodId == id);

            // Döneme bağlı ödeme planlarını kontrol eder.
            var hasPaymentPlans = await _context.StudentPaymentPlans
                .AnyAsync(p => p.AcademicPeriodId == id);

            // Döneme bağlı taksitleri kontrol eder.
            var hasInstallments = await _context.Installments
                .AnyAsync(i => i.AcademicPeriodId == id);

            // Döneme bağlı tahsilatları kontrol eder.
            var hasPayments = await _context.Payments
                .AnyAsync(p => p.AcademicPeriodId == id);

            // Herhangi bir kayıt bulunan eğitim dönemini korur.
            if (hasStudents ||
                hasClassrooms ||
                hasPaymentPlans ||
                hasInstallments ||
                hasPayments)
            {
                TempData["Error"] =
                    "Kayıt bulunan eğitim dönemleri silinemez.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Son kontrolden sonra dönem aktifleştirildiyse silme işlemi yapılmaz.
                // Eş zamanlı eklenen ilişkili kayıtları yabancı anahtarlar korur.
                var deletedCount = await _context.AcademicPeriods
                    .Where(p => p.Id == id && !p.IsActive)
                    .ExecuteDeleteAsync();

                if (deletedCount == 0)
                {
                    TempData["Error"] =
                        "Dönem artık silinemiyor. Listeyi kontrol ediniz.";

                    return RedirectToAction(nameof(Index));
                }
            }
            catch (SqlException exception) when (exception.Number is 547 or 1205)
            {
                TempData["Error"] =
                    "Eğitim dönemi silinemedi.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] =
                "Eğitim dönemi başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        // Eğitim dönemi bilgilerini doğrular.
        private async Task ValidatePeriodAsync(
            AcademicPeriodViewModel model,
            int? currentPeriodId = null)
        {
            // Eğitim dönemi adı boş bırakılamaz.
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Eğitim dönemi adı zorunludur.");
            }
            else
            {
                var periodName = model.Name.Trim();

                // Aynı isimde başka bir eğitim dönemi bulunamaz.
                var nameExists = await _context.AcademicPeriods
                    .AnyAsync(p =>
                        p.Name == periodName &&
                        (!currentPeriodId.HasValue ||
                         p.Id != currentPeriodId.Value));

                if (nameExists)
                {
                    ModelState.AddModelError(
                        nameof(model.Name),
                        "Bu isimde bir eğitim dönemi zaten bulunmaktadır.");
                }
            }

            // Geçersiz tarihlerin kaydedilmesini engeller.
            if (model.StartDate == default)
            {
                ModelState.AddModelError(
                    nameof(model.StartDate),
                    "Geçerli bir başlangıç tarihi giriniz.");
            }

            if (model.EndDate == default)
            {
                ModelState.AddModelError(
                    nameof(model.EndDate),
                    "Geçerli bir bitiş tarihi giriniz.");
            }

            // Bitiş tarihi başlangıç tarihinden önce olamaz.
            if (model.EndDate.Date < model.StartDate.Date)
            {
                ModelState.AddModelError(
                    nameof(model.EndDate),
                    "Bitiş tarihi başlangıç tarihinden önce olamaz.");
            }
        }
    }
}
