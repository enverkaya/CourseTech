using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.Payment;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;

namespace CourseTech.Controllers
{
    // Öğrenci tahsilat işlemlerini gerçekleştirir.
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPdfService _pdfService;

        // Veritabanı ve PDF servislerini alır.
        public PaymentController(
            ApplicationDbContext context,
            IPdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        // Yeni tahsilat ekranını açar.
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Create(int? planId = null)
        {
            // Önceki tahsilat tamamlandıysa eski forma geri dönülmesini engeller.
            if (TempData["PaymentCompleted"] != null)
            {
                TempData.Remove("PaymentCompleted");

                return RedirectToAction(nameof(Index));
            }

            // Yeni tahsilat işlemi için benzersiz kimlik oluşturur.
            var model = new PaymentCreateViewModel
            {
                OperationId = Guid.NewGuid(),
                StudentPaymentPlanId = planId ?? 0
            };

            // Tahsilat ekranındaki seçim listelerini hazırlar.
            await LoadCreateOptionsAsync(model);

            return View(model);
        }

        // Yeni tahsilatı transaction içerisinde kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            PaymentCreateViewModel model)
        {
            // İşlem kimliği zorunludur.
            if (!model.OperationId.HasValue ||
                model.OperationId.Value == Guid.Empty)
            {
                ModelState.AddModelError(
                    nameof(model.OperationId),
                    "Geçerli bir işlem kimliği bulunamadı. Formu yeniden açınız.");
            }

            // Tahsilat tutarı sıfır veya negatif olamaz.
            if (model.Amount <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "Ödeme tutarı sıfırdan büyük olmalıdır.");
            }

            // Tahsilat tutarı yalnızca tam TL olabilir.
            if (model.Amount != decimal.Truncate(model.Amount))
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "Ödeme tutarı kuruş içeremez. Tam TL giriniz.");
            }

            // Yalnızca sistemde tanımlı ödeme yöntemleri kabul edilir.
            var validMethods = new[]
            {
                "Nakit",
                "Kredi Kartı",
                "Havale/EFT"
            };

            if (!validMethods.Contains(model.PaymentMethod))
            {
                ModelState.AddModelError(
                    nameof(model.PaymentMethod),
                    "Geçerli bir ödeme yöntemi seçiniz.");
            }

            // Form doğrulaması başarısızsa kayıt yapılmaz.
            if (!ModelState.IsValid)
            {
                await LoadCreateOptionsAsync(model);

                return View(model);
            }

            var operationId = model.OperationId!.Value;

            try
            {
                return await SavePaymentAsync(model, operationId);
            }
            catch (Exception exception) when (
                exception is DbUpdateException or SqlException { Number: 1205 })
            {
                // Aynı işlem kimliğini koruyarak formu güvenle yeniden göndermeyi sağlar.
                ModelState.AddModelError(string.Empty,
                    "Tahsilat kaydedilemedi. Bilgileri kontrol edip tekrar deneyiniz.");

                await LoadCreateOptionsAsync(model);
                return View(model);
            }
        }

        private async Task<IActionResult> SavePaymentAsync(
            PaymentCreateViewModel model, Guid operationId)
        {
            // Aynı işlem daha önce kaydedildiyse yeni kayıt oluşturmaz.
            var existingPayment = await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.OperationId == operationId);

            if (existingPayment != null)
            {
                return ExistingPaymentResult(existingPayment, model);
            }

            // Borç kontrolü ve tahsilat aynı transaction içinde yapılır.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // Transaction başladıktan sonra işlem kimliğini tekrar kontrol eder.
            existingPayment = await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.OperationId == operationId);

            if (existingPayment != null)
            {
                await transaction.RollbackAsync();

                return ExistingPaymentResult(existingPayment, model);
            }

            // Ödeme planını öğrenci, sınıf, taksit ve tahsilatlarıyla getirir.
            // Öğrencinin silinmiş olması tahsilat yapılmasını engellemez.
            var plan = await _context.StudentPaymentPlans
                .AsNoTracking()
                .Include(p => p.Student)
                    .ThenInclude(s => s!.Classroom)
                .Include(p => p.Payments.Where(payment => !payment.IsCancelled))
                .Include(p => p.Installments)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p =>
                    p.Id == model.StudentPaymentPlanId);

            Installment? selectedInstallment = null;

            if (plan == null)
            {
                ModelState.AddModelError(
                    nameof(model.StudentPaymentPlanId),
                    "Ödeme planı bulunamadı.");
            }
            else
            {
                // İptal edilmemiş tahsilatların toplamını hesaplar.
                var paidAmount = plan.Payments
                    .Where(p => !p.IsCancelled)
                    .Sum(p => p.Amount);

                // Ödeme planındaki toplam kalan borcu hesaplar.
                var remainingAmount =
                    plan.TotalAmount - paidAmount;

                // Toplam eğitim ücretinin aşılmasını engeller.
                if (model.Amount > remainingAmount)
                {
                    ModelState.AddModelError(
                        nameof(model.Amount),
                        $"Maksimum tahsil edilebilir tutar {Math.Max(0, remainingAmount):N0} TL.");
                }

                // Taksit seçilmişse ilgili taksiti kontrol eder.
                if (model.InstallmentId.HasValue)
                {
                    selectedInstallment = plan.Installments
                        .FirstOrDefault(i =>
                            i.Id == model.InstallmentId.Value &&
                            i.AcademicPeriodId == plan.AcademicPeriodId);

                    if (selectedInstallment == null)
                    {
                        ModelState.AddModelError(
                            nameof(model.InstallmentId),
                            "Seçilen taksit bu ödeme planına ait değil.");
                    }
                    else
                    {
                        // Genel ödemeleri de dikkate alarak
                        // taksitlerin gerçek kalan borcunu hesaplar.
                        var remainingByInstallment =
                            InstallmentBalanceCalculator.CalculateRemaining(plan);

                        var installmentRemaining =
                            remainingByInstallment[selectedInstallment.Id];

                        // Taksitin kalan borcundan fazla ödeme alınmasını engeller.
                        if (model.Amount > installmentRemaining)
                        {
                            ModelState.AddModelError(
                                nameof(model.Amount),
                                $"Taksitin kalan tutarı {installmentRemaining:N0} TL.");
                        }
                    }
                }
            }

            // Hatalı işlemi kaydetmeden formu yeniden açar.
            if (!ModelState.IsValid || plan == null)
            {
                await transaction.RollbackAsync();

                await LoadCreateOptionsAsync(model);

                return View(nameof(Create), model);
            }

            // Doğrulanan bilgilerle yeni tahsilat kaydı oluşturur.
            var payment = new Payment
            {
                OperationId = operationId,
                Amount = model.Amount,
                PaymentDate = model.PaymentDate,
                PaymentMethod = model.PaymentMethod,
                Description = model.Description?.Trim(),

                // Tahsilatı ödeme planına bağlar.
                StudentPaymentPlanId = plan.Id,

                // Varsa seçilen taksiti kaydeder.
                InstallmentId = selectedInstallment?.Id,

                // Taksit numarasını tahsilat kaydında saklar.
                InstallmentNumber =
                    selectedInstallment?.InstallmentNumber,

                // Tahsilatın dönemini ödeme planından alır.
                // Geçmiş dönem borçları kendi döneminde kalır.
                AcademicPeriodId = plan.AcademicPeriodId,

                // Öğrenci mevcutsa güncel bilgilerini kullanır.
                // Öğrenci silinmişse ödeme planındaki bilgileri kullanır.
                StudentFirstName =
                    plan.Student?.FirstName ??
                    plan.StudentFirstName,

                StudentLastName =
                    plan.Student?.LastName ??
                    plan.StudentLastName,

                StudentEducationType =
                    plan.Student?.EducationType ??
                    plan.StudentEducationType,

                StudentClassroomName =
                    plan.Student?.Classroom?.Name ??
                    plan.StudentClassroomName,

                IsCancelled = false
            };

            // Yeni tahsilatı veritabanına ekler.
            _context.Payments.Add(payment);

            await _context.SaveChangesAsync();

            // Tahsilat başarılıysa transaction tamamlanır.
            await transaction.CommitAsync();

            TempData["Success"] =
                "Tahsilat başarıyla kaydedildi.";

            TempData["PaymentCompleted"] = true;

            // Kaydedilen tahsilatın makbuzuna 303 GET yönlendirmesi yapar.
            return SeeOtherToAction(
                nameof(Receipt),
                new { id = payment.Id });
        }

        private IActionResult ExistingPaymentResult(
            Payment payment, PaymentCreateViewModel model)
        {
            // Bir işlem kimliği farklı tahsilat bilgileriyle tekrar kullanılamaz.
            if (payment.StudentPaymentPlanId != model.StudentPaymentPlanId ||
                payment.InstallmentId != model.InstallmentId ||
                payment.Amount != model.Amount ||
                payment.PaymentDate != model.PaymentDate ||
                payment.PaymentMethod != model.PaymentMethod ||
                payment.Description != model.Description?.Trim())
            {
                return Conflict("Bu işlem kimliği farklı tahsilat bilgileriyle kullanılmış.");
            }

            TempData["Success"] = "Bu tahsilat daha önce kaydedilmiş.";
            TempData["PaymentCompleted"] = true;
            return SeeOtherToAction(nameof(Receipt), new { id = payment.Id });
        }

        // Seçilen ödeme planına ait taksitleri getirir.
        [HttpGet]
        public async Task<IActionResult> GetInstallments(int planId)
        {
            // Öğrenci silinmiş olsa bile ödeme planını getirir.
            var plan = await _context.StudentPaymentPlans
                .AsNoTracking()
                .Include(p => p.Installments)
                .Include(p => p.Payments.Where(payment => !payment.IsCancelled))
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == planId);

            // Ödeme planı bulunamazsa boş liste döndürür.
            if (plan == null)
            {
                return Json(Array.Empty<object>());
            }

            // Doğrudan ve genel ödemeleri dikkate alarak
            // her taksitin kalan borcunu hesaplar.
            var remainingByInstallment =
                InstallmentBalanceCalculator.CalculateRemaining(plan);

            // Taksitleri numaralarına göre sıralar.
            var installments = plan.Installments
                .OrderBy(i => i.InstallmentNumber)
                .ThenBy(i => i.Id)
                .Select(i => new
                {
                    id = i.Id,
                    installmentNumber = i.InstallmentNumber,
                    amount = i.Amount,
                    remaining = remainingByInstallment[i.Id]
                })
                .ToList();

            return Json(installments);
        }

        // Tahsilatları eğitim dönemine göre listeler.
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            string? paymentMethod,
            bool? isCancelled,
            int page = 1,
            int? academicPeriodId = null)
        {
            page = Math.Max(1, page);

            const int pageSize = 10;

            // Dönem seçilmemişse aktif eğitim dönemini getirir.
            if (!academicPeriodId.HasValue)
            {
                academicPeriodId = await _context.AcademicPeriods
                    .Where(p => p.IsActive)
                    .Select(p => (int?)p.Id)
                    .FirstOrDefaultAsync();
            }

            // Tahsilatları seçilen eğitim dönemine göre sorgular.
            var query = _context.Payments
                .AsNoTracking()
                .Where(p => p.AcademicPeriodId == academicPeriodId)
                .AsQueryable();

            // Tahsilat sırasında saklanan öğrenci adına göre arama yapar.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(p =>
                    p.StudentFirstName.Contains(searchTerm) ||
                    p.StudentLastName.Contains(searchTerm) ||
                    (p.StudentFirstName + " " +
                     p.StudentLastName).Contains(searchTerm));
            }

            // Ödeme yöntemine göre filtreleme yapar.
            if (!string.IsNullOrWhiteSpace(paymentMethod))
            {
                query = query.Where(p =>
                    p.PaymentMethod == paymentMethod);
            }

            // İptal durumuna göre filtreleme yapar.
            if (isCancelled.HasValue)
            {
                query = query.Where(p =>
                    p.IsCancelled == isCancelled.Value);
            }

            // Toplam kayıt sayısını hesaplar.
            var totalCount = await query.CountAsync();

            var totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            page = Math.Min(page, totalPages);

            // İptal edilmemiş tahsilatların toplamını hesaplar.
            var totalPaidAmount = await query
                .Where(p => !p.IsCancelled)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // İstenen sayfadaki tahsilatları getirir.
            var payments = await query
                .OrderByDescending(p => p.PaymentDate)
                .ThenByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Tahsilat bilgilerini liste ViewModel'ine aktarır.
            var paymentItems = payments.Select(p =>
                new PaymentListItemViewModel
                {
                    Id = p.Id,

                    // Tahsilat sırasında saklanan öğrenci bilgilerini kullanır.
                    StudentFullName =
                        p.StudentFirstName + " " +
                        p.StudentLastName,

                    StudentPaymentPlanId =
                        p.StudentPaymentPlanId,

                    InstallmentNumber =
                        p.InstallmentNumber,

                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                    IsCancelled = p.IsCancelled,
                    Description = p.Description
                })
                .ToList();

            // Eğitim dönemi seçim listesini hazırlar.
            ViewBag.AcademicPeriods = await _context.AcademicPeriods
                .AsNoTracking()
                .OrderByDescending(p => p.StartDate)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name,
                    Selected = p.Id == academicPeriodId
                })
                .ToListAsync();

            ViewBag.AcademicPeriodId = academicPeriodId;

            // Liste sayfasının ihtiyaç duyduğu bilgileri hazırlar.
            var model = new PaymentListViewModel
            {
                Payments = paymentItems,
                SearchTerm = searchTerm,
                PaymentMethod = paymentMethod,
                IsCancelled = isCancelled,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPaidAmount = totalPaidAmount,

                PaymentMethods = new List<string>
                {
                    "Nakit",
                    "Kredi Kartı",
                    "Havale/EFT"
                }
            };

            return View(model);
        }

        // Tahsilatın detaylarını gösterir.
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await GetPaymentDetailsAsync(id.Value);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // Tahsilat iptal ekranını açar.
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Cancel(int? id)
        {
            if (id == null)
                return NotFound();

            // İptal edilecek tahsilatı getirir.
            var payment = await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null)
                return NotFound();

            // Daha önce iptal edilmiş tahsilatın tekrar iptal edilmesini engeller.
            if (payment.IsCancelled)
            {
                return BadRequest(
                    "Bu tahsilat zaten iptal edilmiş.");
            }

            // İptal ekranında gösterilecek bilgileri hazırlar.
            var model = new PaymentCancelViewModel
            {
                Id = payment.Id,
                Amount = payment.Amount,

                // Öğrenci silinse bile tahsilattaki bilgiler korunur.
                StudentFullName =
                    payment.StudentFirstName + " " +
                    payment.StudentLastName
            };

            return View(model);
        }

        // Tahsilatı iptal eder, kaydı silmez.
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(
            PaymentCancelViewModel model)
        {
            // İptal nedeni boş bırakılamaz.
            if (string.IsNullOrWhiteSpace(model.CancellationReason))
            {
                ModelState.AddModelError(
                    nameof(model.CancellationReason),
                    "İptal nedeni zorunludur.");
            }

            // İptal nedeni doğrulaması başarısızsa kayıt değiştirilmez.
            if (!ModelState.IsValid)
            {
                var invalidPayment = await _context.Payments
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == model.Id);

                if (invalidPayment == null)
                    return NotFound();

                model.Amount = invalidPayment.Amount;

                model.StudentFullName =
                    invalidPayment.StudentFirstName + " " +
                    invalidPayment.StudentLastName;

                return View(model);
            }

            try
            {
                return await CancelPaymentAsync(model);
            }
            catch (Exception exception) when (
                exception is DbUpdateException or SqlException { Number: 1205 })
            {
                // Eş zamanlı güncellemede geçerli iptal durumunu detay ekranından gösterir.
                TempData["Error"] =
                    "Tahsilat iptal edilemedi. Durumu kontrol edip gerekirse tekrar deneyiniz.";

                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
        }

        private async Task<IActionResult> CancelPaymentAsync(PaymentCancelViewModel model)
        {
            // Tahsilat iptalini transaction içerisinde gerçekleştirir.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // İptal edilecek tahsilatı getirir.
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.Id == model.Id);

            if (payment == null)
            {
                await transaction.RollbackAsync();

                return NotFound();
            }

            // Daha önce iptal edilmiş tahsilatın tekrar iptal edilmesini engeller.
            if (payment.IsCancelled)
            {
                await transaction.RollbackAsync();

                return BadRequest(
                    "Bu tahsilat zaten iptal edilmiş.");
            }

            // Formdaki öğrenci ve tutar bilgilerini veritabanından alır.
            model.Amount = payment.Amount;

            model.StudentFullName =
                payment.StudentFirstName + " " +
                payment.StudentLastName;

            // Tahsilatı silmeden iptal durumuna getirir.
            payment.IsCancelled = true;

            // Tahsilatın iptal edilme nedenini kaydeder.
            payment.CancellationReason =
                model.CancellationReason.Trim();

            // Tahsilatın iptal edildiği tarih ve saati kaydeder.
            payment.CancelledDate = DateTime.UtcNow;

            // Tahsilatı iptal eden kullanıcının kimliğini kaydeder.
            payment.CancelledByUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            // İptal bilgilerini veritabanına kaydeder.
            await _context.SaveChangesAsync();

            // İptal işlemi başarılıysa transaction tamamlanır.
            await transaction.CommitAsync();

            TempData["Success"] =
                "Tahsilat başarıyla iptal edildi.";

            // Tahsilatın ait olduğu eğitim dönemine geri döner.
            return RedirectToAction(nameof(Index), new
            {
                academicPeriodId = payment.AcademicPeriodId
            });
        }

        // Tahsilat makbuzunu yazdırma ekranında gösterir.
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Receipt(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await GetPaymentDetailsAsync(id.Value);

            if (model == null)
                return NotFound();

            // İptal edilmiş tahsilatlar için makbuz oluşturulmaz.
            if (model.IsCancelled)
            {
                return BadRequest(
                    "İptal edilmiş tahsilat için makbuz oluşturulamaz.");
            }

            return View(model);
        }

        // PDF servisi üzerinden tahsilat makbuzunu indirir.
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> DownloadReceipt(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await GetPaymentDetailsAsync(id.Value);

            if (model == null)
                return NotFound();

            // İptal edilmiş tahsilatlar için PDF oluşturulmaz.
            if (model.IsCancelled)
            {
                return BadRequest(
                    "İptal edilmiş tahsilat için PDF makbuz oluşturulamaz.");
            }

            var pdfBytes = _pdfService.GenerateReceipt(model);

            var fileName =
                $"Tahsilat_Makbuzu_{model.Id}.pdf";

            return File(
                pdfBytes,
                "application/pdf",
                fileName);
        }

        // Tahsilat detaylarını veritabanından hazırlar.
        private async Task<PaymentDetailsViewModel?> GetPaymentDetailsAsync(
            int id)
        {
            // Tahsilatı eğitim dönemi ve ödeme planı bilgileriyle getirir.
            // Öğrenci silinmiş olsa bile tahsilat bilgilerine erişilebilir.
            var payment = await _context.Payments
                .AsNoTracking()
                .Include(p => p.AcademicPeriod)
                .Include(p => p.StudentPaymentPlan)
                .FirstOrDefaultAsync(p => p.Id == id);

            // Tahsilat bulunamazsa null döndürür.
            if (payment == null)
                return null;

            // Tahsilat sırasında saklanan bilgileri ViewModel'e aktarır.
            return new PaymentDetailsViewModel
            {
                Id = payment.Id,

                // Öğrencinin tahsilat sırasında saklanan adı ve soyadı.
                StudentFullName =
                    payment.StudentFirstName + " " +
                    payment.StudentLastName,

                // Öğrencinin tahsilat sırasında saklanan eğitim türü.
                StudentEducationType =
                    payment.StudentEducationType,

                // Öğrencinin tahsilat sırasında saklanan sınıf bilgisi.
                StudentClassroomName =
                    payment.StudentClassroomName,

                // Öğrencinin silinip silinmediğini belirler.
                IsStudentDeleted =
                    payment.StudentPaymentPlan.StudentId == null,

                // Tahsilatın ait olduğu eğitim döneminin kimliği.
                AcademicPeriodId =
                    payment.AcademicPeriodId,

                // Tahsilatın ait olduğu eğitim döneminin adı.
                AcademicPeriodName =
                    payment.AcademicPeriod.Name,

                // Tahsilatın bağlı olduğu ödeme planı.
                StudentPaymentPlanId =
                    payment.StudentPaymentPlanId,

                // Tahsilat sırasında saklanan taksit numarası.
                InstallmentNumber =
                    payment.InstallmentNumber,

                // Tahsilat bilgileri.
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                Description = payment.Description,

                // Tahsilatın iptal bilgileri.
                IsCancelled = payment.IsCancelled,
                CancellationReason = payment.CancellationReason,
                CancelledDate = payment.CancelledDate,
                CancelledByUserId = payment.CancelledByUserId
            };
        }

        // Tahsilat ekranındaki seçim listelerini hazırlar.
        private async Task LoadCreateOptionsAsync(
            PaymentCreateViewModel model)
        {
            // Tüm eğitim dönemlerindeki ödeme planlarını getirir.
            // Öğrencinin silinmiş olması ödeme planını listeden kaldırmaz.
            var plans = await _context.StudentPaymentPlans
                .AsNoTracking()
                .Select(p => new
                {
                    p.Id,
                    p.StudentId,

                    FirstName = p.Student != null
                        ? p.Student.FirstName
                        : p.StudentFirstName,

                    LastName = p.Student != null
                        ? p.Student.LastName
                        : p.StudentLastName,

                    AcademicPeriodName =
                        p.AcademicPeriod.Name,

                    AcademicPeriodStartDate =
                        p.AcademicPeriod.StartDate,

                    IsActivePeriod =
                        p.AcademicPeriod.IsActive,

                    p.TotalAmount,

                    PaidAmount = p.Payments
                        .Where(payment => !payment.IsCancelled)
                        .Sum(payment => (decimal?)payment.Amount) ?? 0
                })
                .OrderByDescending(p => p.IsActivePeriod)
                .ThenByDescending(p => p.AcademicPeriodStartDate)
                .ThenBy(p => p.FirstName)
                .ThenBy(p => p.LastName)
                .ThenBy(p => p.Id)
                .ToListAsync();

            // Tahsilat ekranındaki ödeme planı seçim listesini oluşturur.
            model.StudentPaymentPlanOptions = plans
                .Select(p =>
                {
                    // Ödeme planının kalan borcunu hesaplar.
                    var remainingAmount = Math.Max(
                        0,
                        p.TotalAmount - p.PaidAmount);

                    // Öğrencinin silinmiş olup olmadığını belirtir.
                    var studentStatus = p.StudentId == null
                        ? " - Silinmiş Öğrenci"
                        : string.Empty;

                    return new SelectListItem
                    {
                        Value = p.Id.ToString(),

                        Text =
                            $"{p.FirstName} {p.LastName}" +
                            $" - {p.AcademicPeriodName}" +
                            $" - Kalan: {remainingAmount:N0} TL" +
                            studentStatus,

                        // Borcu tamamen ödenmiş planların seçilmesini engeller.
                        Disabled = remainingAmount <= 0
                    };
                })
                .ToList();

            // Önceden yüklenmiş taksit seçeneklerini temizler.
            model.InstallmentOptions.Clear();

            // Seçilen plana ait taksitleri yükler.
            if (model.StudentPaymentPlanId > 0)
            {
                var plan = await _context.StudentPaymentPlans
                    .AsNoTracking()
                    .Include(p => p.Installments)
                    .Include(p => p.Payments.Where(payment => !payment.IsCancelled))
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(p =>
                        p.Id == model.StudentPaymentPlanId);

                if (plan != null)
                {
                    // Taksitlerin gerçek kalan borçlarını hesaplar.
                    var remainingByInstallment =
                        InstallmentBalanceCalculator.CalculateRemaining(plan);

                    // Taksitleri numaralarına göre sıralar.
                    model.InstallmentOptions = plan.Installments
                        .OrderBy(i => i.InstallmentNumber)
                        .ThenBy(i => i.Id)
                        .Select(i =>
                        {
                            var remaining =
                                remainingByInstallment[i.Id];

                            return new SelectListItem
                            {
                                Value = i.Id.ToString(),

                                Text =
                                    $"{i.InstallmentNumber}. Taksit - " +
                                    $"Kalan: {remaining:N0} TL",

                                // Borcu tamamen ödenmiş taksitleri pasifleştirir.
                                Disabled = remaining <= 0
                            };
                        })
                        .ToList();
                }
            }

            // Kullanılabilecek ödeme yöntemlerini hazırlar.
            model.PaymentMethodOptions = new List<SelectListItem>
            {
                new()
                {
                    Value = "Nakit",
                    Text = "Nakit"
                },

                new()
                {
                    Value = "Kredi Kartı",
                    Text = "Kredi Kartı"
                },

                new()
                {
                    Value = "Havale/EFT",
                    Text = "Havale / EFT"
                }
            };
        }

        // İşlem sonrasında tarayıcıyı GET isteğiyle
        // belirtilen sayfaya yönlendirir.
        private IActionResult SeeOtherToAction(
            string actionName,
            object? routeValues = null)
        {
            // Yönlendirilecek sayfanın URL adresini oluşturur.
            var url = Url.Action(actionName, routeValues);

            if (string.IsNullOrEmpty(url))
            {
                throw new InvalidOperationException(
                    "Yönlendirme adresi oluşturulamadı.");
            }

            // HTTP 303 durum koduyla tarayıcıya GET isteği yapmasını bildirir.
            Response.StatusCode =
                StatusCodes.Status303SeeOther;

            // Tarayıcının yönlendirileceği adresi belirtir.
            Response.Headers.Location = url;

            return new EmptyResult();
        }
    }
}
