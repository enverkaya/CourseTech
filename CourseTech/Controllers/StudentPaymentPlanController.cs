using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.StudentPaymentPlan;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Öğrenci ödeme planı işlemlerini gerçekleştirir.
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class StudentPaymentPlanController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Veritabanı bağlantısını alır.
        public StudentPaymentPlanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Ödeme planlarını eğitim dönemine göre listeler.
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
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

            // Ödeme planlarını eğitim dönemine göre sorgular.
            var query = _context.StudentPaymentPlans
                .AsNoTracking()
                .Include(p => p.Student)
                .Where(p => p.AcademicPeriodId == academicPeriodId)
                .AsQueryable();

            // Aktif ve silinmiş öğrencilerin adlarına göre arama yapar.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(p =>
                    (p.Student != null &&
                     (p.Student.FirstName.Contains(searchTerm) ||
                      p.Student.LastName.Contains(searchTerm))) ||

                    (p.Student == null &&
                     (p.StudentFirstName.Contains(searchTerm) ||
                      p.StudentLastName.Contains(searchTerm))));
            }

            // Toplam kayıt sayısını hesaplar.
            var totalCount = await query.CountAsync();

            var totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            page = Math.Min(page, totalPages);

            // İstenen sayfadaki ödeme planlarını getirir.
            var plans = await query
                .OrderByDescending(p => p.CreatedDate)
                .ThenByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(p => p.Installments)
                .Include(p => p.Payments)
                .AsSplitQuery()
                .ToListAsync();

            // Entity bilgilerini liste ViewModel'ine aktarır.
            var paymentPlans = plans.Select(p =>
                new StudentPaymentPlanListItemViewModel
                {
                    Id = p.Id,

                    // Öğrenci silinmişse saklanan bilgileri kullanır.
                    StudentFullName = p.Student != null
                        ? p.Student.FirstName + " " + p.Student.LastName
                        : p.StudentFirstName + " " + p.StudentLastName,

                    TotalAmount = p.TotalAmount,

                    // İptal edilmemiş tahsilatları toplar.
                    PaidAmount = p.Payments
                        .Where(payment => !payment.IsCancelled)
                        .Sum(payment => payment.Amount),

                    CreatedDate = p.CreatedDate,
                    InstallmentCount = p.Installments.Count
                }).ToList();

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
            var model = new StudentPaymentPlanListViewModel
            {
                PaymentPlans = paymentPlans,
                SearchTerm = searchTerm,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return View(model);
        }

        // Ödeme planının tüm detaylarını getirir.
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            // Ödeme planını öğrenci, dönem, taksit ve tahsilatlarıyla getirir.
            var plan = await _context.StudentPaymentPlans
                .AsNoTracking()
                .Include(p => p.Student)
                .Include(p => p.AcademicPeriod)
                .Include(p => p.Installments)
                .Include(p => p.Payments)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
                return NotFound();

            // Eğitim dönemi ve öğrenci durumunu View tarafına aktarır.
            ViewBag.AcademicPeriodId = plan.AcademicPeriodId;
            ViewBag.AcademicPeriodName = plan.AcademicPeriod.Name;
            ViewBag.IsStudentDeleted = plan.StudentId == null;
            ViewBag.StudentDeletedDate = plan.StudentDeletedDate;

            // Tahsilat ekranıyla aynı sırada genel ödemeleri taksitlere dağıtır.
            var remainingByInstallment =
                InstallmentBalanceCalculator.CalculateRemaining(plan);

            // Entity bilgilerini detay ViewModel'ine aktarır.
            var model = new StudentPaymentPlanDetailsViewModel
            {
                Id = plan.Id,
                StudentId = plan.StudentId,

                // Öğrenci silinmişse ödeme planındaki bilgileri kullanır.
                StudentFullName = plan.Student != null
                    ? plan.Student.FirstName + " " + plan.Student.LastName
                    : plan.StudentFirstName + " " + plan.StudentLastName,

                StudentPhoneNumber = plan.Student != null
                    ? plan.Student.PhoneNumber
                    : plan.StudentPhoneNumber,

                TotalAmount = plan.TotalAmount,

                // İptal edilmemiş tahsilatları toplar.
                PaidAmount = plan.Payments
                    .Where(p => !p.IsCancelled)
                    .Sum(p => p.Amount),

                CreatedDate = plan.CreatedDate,
                Description = plan.Description,

                // Ödeme planına bağlı taksitleri listeler.
                Installments = plan.Installments
                    .OrderBy(i => i.InstallmentNumber)
                    .Select(i => new PaymentPlanInstallmentViewModel
                    {
                        Id = i.Id,
                        InstallmentNumber = i.InstallmentNumber,
                        Amount = i.Amount,
                        DueDate = i.DueDate,
                        Description = i.Description,

                        // Doğrudan tahsilatları ve taksite dağıtılan genel ödemeleri içerir.
                        PaidAmount = i.Amount - remainingByInstallment[i.Id]
                    })
                    .ToList(),

                // Ödeme planına bağlı tahsilatları listeler.
                Payments = plan.Payments
                    .OrderByDescending(p => p.PaymentDate)
                    .Select(p => new PaymentPlanPaymentViewModel
                    {
                        Id = p.Id,
                        Amount = p.Amount,
                        PaymentDate = p.PaymentDate,
                        PaymentMethod = p.PaymentMethod,

                        // Tahsilat sırasında saklanan taksit numarasını kullanır.
                        InstallmentNumber = p.InstallmentNumber ??
                            plan.Installments
                                .Where(i => i.Id == p.InstallmentId)
                                .Select(i => (int?)i.InstallmentNumber)
                                .FirstOrDefault(),

                        IsCancelled = p.IsCancelled,
                        Description = p.Description,
                        CancellationReason = p.CancellationReason
                    })
                    .ToList()
            };

            return View(model);
        }

        // Yeni ödeme planı oluşturma sayfasını açar.
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create()
        {
            // Aktif eğitim dönemini getirir.
            var academicPeriod = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IsActive);

            if (academicPeriod == null)
            {
                TempData["Error"] =
                    "Ödeme planı oluşturmadan önce aktif bir eğitim dönemi oluşturunuz.";

                return RedirectToAction(nameof(Index));
            }

            var model = new StudentPaymentPlanViewModel
            {
                InstallmentCount = 1,

                Installments = new List<PaymentPlanInstallmentInputViewModel>
                {
                    new()
                    {
                        InstallmentNumber = 1,
                        Amount = 0,
                        DueDate = DateTime.Today
                    }
                }
            };

            ViewBag.AcademicPeriodName = academicPeriod.Name;

            // Aktif eğitim dönemindeki öğrencileri getirir.
            await LoadStudentOptionsAsync(
                model,
                academicPeriod.Id);

            return View(model);
        }

        // Ödeme planını ve ona bağlı taksitleri birlikte kaydeder.
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            StudentPaymentPlanViewModel model)
        {
            // Öğrenci silme ve ödeme planı oluşturma işlemlerinin
            // eş zamanlı olarak tutarsız kayıt oluşturmasını önler.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            // Aktif eğitim dönemini getirir.
            var academicPeriod = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IsActive);

            if (academicPeriod == null)
            {
                TempData["Error"] =
                    "Aktif bir eğitim dönemi bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            // Seçilen öğrenciyi sınıf bilgisiyle birlikte getirir.
            var student = await _context.Students
                .AsNoTracking()
                .Include(s => s.Classroom)
                .FirstOrDefaultAsync(s =>
                    s.Id == model.StudentId &&
                    s.AcademicPeriodId == academicPeriod.Id);

            if (student == null)
            {
                ModelState.AddModelError(
                    nameof(model.StudentId),
                    "Aktif eğitim dönemine ait geçerli bir öğrenci seçiniz.");
            }

            // Eğitim ücretinin tam TL olmasını zorunlu tutar.
            if (model.TotalAmount != decimal.Truncate(model.TotalAmount))
            {
                ModelState.AddModelError(
                    nameof(model.TotalAmount),
                    "Eğitim ücreti kuruş içeremez. Tam TL giriniz.");
            }

            // Eğitim ücretinin sıfırdan büyük olmasını sağlar.
            if (model.TotalAmount <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.TotalAmount),
                    "Eğitim ücreti sıfırdan büyük olmalıdır.");
            }

            // Taksit sayısı ve girilen taksit bilgilerini doğrular.
            ValidateInstallments(model);

            if (!ModelState.IsValid || student == null)
            {
                ViewBag.AcademicPeriodName = academicPeriod.Name;

                await LoadStudentOptionsAsync(
                    model,
                    academicPeriod.Id);

                return View(model);
            }

            // Yeni ödeme planını oluşturur.
            var plan = new StudentPaymentPlan
            {
                StudentId = student.Id,
                TotalAmount = model.TotalAmount,
                Description = model.Description?.Trim(),
                CreatedDate = DateTime.UtcNow,

                // Ödeme planının eğitim dönemini belirler.
                AcademicPeriodId = student.AcademicPeriodId,

                // Taksitleri ana ödeme planına bağlar.
                Installments = model.Installments
                    .Select((item, index) => new Installment
                    {
                        InstallmentNumber = index + 1,
                        Amount = item.Amount,
                        DueDate = item.DueDate.Date,
                        Description = item.Description?.Trim(),

                        // Taksitin eğitim dönemini belirler.
                        AcademicPeriodId = student.AcademicPeriodId
                    })
                    .ToList()
            };

            // Öğrenci bilgilerini finansal kayıt içerisinde saklar.
            CopyStudentInformation(plan, student);

            _context.StudentPaymentPlans.Add(plan);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["Success"] =
                "Ödeme planı ve taksitler başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index), new
            {
                academicPeriodId = academicPeriod.Id
            });
        }

        // Taksit sayısı, tutarları ve toplam eğitim ücretini doğrular.
        private void ValidateInstallments(
            StudentPaymentPlanViewModel model)
        {
            if (model.Installments == null ||
                model.Installments.Count != model.InstallmentCount ||
                model.Installments.Count is < 1 or > 120)
            {
                ModelState.AddModelError(
                    nameof(model.Installments),
                    "Girilen taksit sayısı ile taksit listesi uyuşmuyor.");

                return;
            }

            decimal installmentTotal = 0;

            for (int i = 0; i < model.Installments.Count; i++)
            {
                var installment = model.Installments[i];

                // Geçersiz büyük tutarlar toplanmadan önce durdurulur.
                if (installment.Amount > StudentPaymentPlanViewModel.MaximumWholeAmountValue ||
                    installment.Amount < -StudentPaymentPlanViewModel.MaximumWholeAmountValue)
                {
                    ModelState.AddModelError(
                        $"Installments[{i}].Amount",
                        "Taksit tutarı geçerli tutar aralığında olmalıdır.");
                    return;
                }

                if (installment.Amount <= 0)
                {
                    ModelState.AddModelError(
                        $"Installments[{i}].Amount",
                        "Taksit tutarı sıfırdan büyük olmalıdır.");
                }

                if (installment.Amount !=
                    decimal.Truncate(installment.Amount))
                {
                    ModelState.AddModelError(
                        $"Installments[{i}].Amount",
                        "Taksit tutarı kuruş içeremez.");
                }

                if (installment.DueDate == DateTime.MinValue)
                {
                    ModelState.AddModelError(
                        $"Installments[{i}].DueDate",
                        "Son ödeme tarihi seçilmelidir.");
                }

                installmentTotal += installment.Amount;
            }

            // Taksitlerin toplamı eğitim ücretine eşit olmalıdır.
            if (installmentTotal != model.TotalAmount)
            {
                ModelState.AddModelError(
                    nameof(model.Installments),
                    $"Taksitlerin toplamı {model.TotalAmount:N0} TL olmalıdır.");
            }
        }

        // Ödeme planını taksitleriyle birlikte düzenleme sayfasında gösterir.
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var plan = await _context.StudentPaymentPlans
                .AsNoTracking()
                .Include(p => p.AcademicPeriod)
                .Include(p => p.Installments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
                return NotFound();

            // Silinmiş öğrenciye ait ödeme planının değiştirilmesini engeller.
            if (!plan.StudentId.HasValue)
            {
                TempData["Error"] =
                    "Silinmiş öğrenciye ait ödeme planı düzenlenemez.";

                return RedirectToAction(nameof(Details), new
                {
                    id = plan.Id
                });
            }

            var model = new StudentPaymentPlanViewModel
            {
                Id = plan.Id,
                StudentId = plan.StudentId.Value,
                TotalAmount = plan.TotalAmount,
                Description = plan.Description,

                InstallmentCount = plan.Installments.Count,

                Installments = plan.Installments
                    .OrderBy(i => i.InstallmentNumber)
                    .Select(i => new PaymentPlanInstallmentInputViewModel
                    {
                        Id = i.Id,
                        InstallmentNumber = i.InstallmentNumber,
                        Amount = i.Amount,
                        DueDate = i.DueDate,
                        Description = i.Description
                    })
                    .ToList()
            };

            ViewBag.AcademicPeriodName = plan.AcademicPeriod.Name;

            // Ödeme planının kendi eğitim dönemindeki öğrencileri getirir.
            ViewBag.AcademicPeriodId = plan.AcademicPeriodId;
            await LoadStudentOptionsAsync(
                model,
                plan.AcademicPeriodId);

            return View(model);
        }

        // Ödeme planını ve bağlı taksitleri günceller.
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            StudentPaymentPlanViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            // Finansal kayıtların eş zamanlı değiştirilmesine karşı
            // transaction başlatır.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            // Ödeme planını taksit ve tahsilat geçmişiyle getirir.
            var plan = await _context.StudentPaymentPlans
                .Include(p => p.AcademicPeriod)
                .Include(p => p.Installments)
                    .ThenInclude(i => i.Payments)
                .Include(p => p.Payments)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
                return NotFound();

            ViewBag.AcademicPeriodId = plan.AcademicPeriodId;

            // Silinmiş öğrenciye ait ödeme planının değiştirilmesini engeller.
            if (!plan.StudentId.HasValue)
            {
                TempData["Error"] =
                    "Silinmiş öğrenciye ait ödeme planı düzenlenemez.";

                return RedirectToAction(nameof(Details), new
                {
                    id = plan.Id
                });
            }

            // Seçilen öğrencinin ödeme planıyla aynı dönemde olduğunu kontrol eder.
            var student = await _context.Students
                .AsNoTracking()
                .Include(s => s.Classroom)
                .FirstOrDefaultAsync(s =>
                    s.Id == model.StudentId &&
                    s.AcademicPeriodId == plan.AcademicPeriodId);

            if (student == null)
            {
                ModelState.AddModelError(
                    nameof(model.StudentId),
                    "Ödeme planının eğitim dönemine ait geçerli bir öğrenci seçiniz.");
            }

            // Gerçekleşmiş tahsilatları hesaplar.
            var paidAmount = plan.Payments
                .Where(p => !p.IsCancelled)
                .Sum(p => p.Amount);

            if (model.TotalAmount < paidAmount)
            {
                ModelState.AddModelError(
                    nameof(model.TotalAmount),
                    "Eğitim ücreti, tahsil edilen toplam tutardan düşük olamaz.");
            }

            // Tahsilat geçmişi bulunan planın öğrencisini değiştirmez.
            if (plan.Payments.Any() &&
                model.StudentId != plan.StudentId)
            {
                ModelState.AddModelError(
                    nameof(model.StudentId),
                    "Tahsilat geçmişi bulunan ödeme planının öğrencisi değiştirilemez.");
            }

            // Eğitim ücretinin tam TL olmasını zorunlu tutar.
            if (model.TotalAmount != decimal.Truncate(model.TotalAmount))
            {
                ModelState.AddModelError(
                    nameof(model.TotalAmount),
                    "Eğitim ücreti kuruş içeremez. Tam TL giriniz.");
            }

            if (model.TotalAmount <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.TotalAmount),
                    "Eğitim ücreti sıfırdan büyük olmalıdır.");
            }

            // Taksit sayısını ve toplam tutarı kontrol eder.
            ValidateInstallments(model);

            // Taksit listesi gönderilmediyse düzenlemeyi durdurur.
            if (model.Installments == null)
            {
                ViewBag.AcademicPeriodName =
                    plan.AcademicPeriod.Name;

                await LoadStudentOptionsAsync(
                    model,
                    plan.AcademicPeriodId);

                return View(model);
            }

            // Gönderilen mevcut taksit ID değerlerini kontrol eder.
            var submittedIds = model.Installments
                .Where(i => i.Id > 0)
                .Select(i => i.Id)
                .ToList();

            if (submittedIds.Distinct().Count() != submittedIds.Count)
            {
                ModelState.AddModelError(
                    nameof(model.Installments),
                    "Aynı taksit birden fazla gönderilemez.");
            }

            // Başka bir ödeme planına ait taksitlerin değiştirilmesini engeller.
            if (submittedIds.Any(idValue =>
                !plan.Installments.Any(i => i.Id == idValue)))
            {
                ModelState.AddModelError(
                    nameof(model.Installments),
                    "Geçersiz taksit kaydı gönderildi.");
            }

            // Taksit numaralarının benzersiz ve sıralı olmasını kontrol eder.
            var installmentNumbers = model.Installments
                .Select(i => i.InstallmentNumber)
                .OrderBy(number => number)
                .ToList();

            if (!installmentNumbers.SequenceEqual(
                Enumerable.Range(1, model.Installments.Count)))
            {
                ModelState.AddModelError(
                    nameof(model.Installments),
                    "Taksit numaraları 1'den başlamalı ve sıralı olmalıdır.");
            }

            // Tahsilat geçmişi bulunan taksitlerin korunmasını sağlar.
            foreach (var existing in plan.Installments)
            {
                var submitted = model.Installments
                    .FirstOrDefault(i => i.Id == existing.Id);

                bool hasPaymentHistory = existing.Payments.Any();

                if (hasPaymentHistory)
                {
                    if (submitted == null)
                    {
                        ModelState.AddModelError(
                            nameof(model.Installments),
                            $"{existing.InstallmentNumber}. taksit tahsilat geçmişi nedeniyle silinemez.");

                        continue;
                    }

                    if (submitted.InstallmentNumber != existing.InstallmentNumber ||
                        submitted.Amount != existing.Amount ||
                        submitted.DueDate.Date != existing.DueDate.Date ||
                        submitted.Description?.Trim() != existing.Description?.Trim())
                    {
                        ModelState.AddModelError(
                            nameof(model.Installments),
                            $"{existing.InstallmentNumber}. taksit tahsilat geçmişi nedeniyle değiştirilemez.");
                    }
                }
            }

            if (!ModelState.IsValid || student == null)
            {
                ViewBag.AcademicPeriodName =
                    plan.AcademicPeriod.Name;

                await LoadStudentOptionsAsync(
                    model,
                    plan.AcademicPeriodId);

                return View(model);
            }

            // Ödeme planının ana bilgilerini günceller.
            plan.StudentId = student.Id;
            plan.TotalAmount = model.TotalAmount;
            plan.Description = model.Description?.Trim();

            // Öğrenci bilgilerini ödeme planında günceller.
            CopyStudentInformation(plan, student);

            // Gönderilmeyen ve tahsilat geçmişi bulunmayan taksitleri siler.
            var removedInstallments = plan.Installments
                .Where(i =>
                    !submittedIds.Contains(i.Id) &&
                    !i.Payments.Any())
                .ToList();

            foreach (var installment in removedInstallments)
            {
                _context.Installments.Remove(installment);
            }

            // Silinen taksitleri veritabanına uygular.
            await _context.SaveChangesAsync();

            // Taksit numaraları değişirken benzersiz index çakışmasını önler.
            var changedInstallments = plan.Installments
                .Where(i =>
                    submittedIds.Contains(i.Id) &&
                    !i.Payments.Any() &&
                    model.Installments.Any(item =>
                        item.Id == i.Id &&
                        item.InstallmentNumber != i.InstallmentNumber))
                .ToList();

            int temporaryNumber = Math.Max(
                plan.Installments
                    .Select(i => i.InstallmentNumber)
                    .DefaultIfEmpty(0)
                    .Max(),
                model.Installments.Count);

            foreach (var installment in changedInstallments)
            {
                installment.InstallmentNumber = ++temporaryNumber;
            }

            await _context.SaveChangesAsync();

            // Mevcut taksitleri günceller, yeni taksitleri ekler.
            foreach (var item in model.Installments)
            {
                if (item.Id > 0)
                {
                    var existing = plan.Installments
                        .First(i => i.Id == item.Id);

                    // Tahsilat geçmişi olan taksitlere dokunmaz.
                    if (existing.Payments.Any())
                        continue;

                    existing.InstallmentNumber =
                        item.InstallmentNumber;

                    existing.Amount = item.Amount;
                    existing.DueDate = item.DueDate.Date;
                    existing.Description = item.Description?.Trim();
                }
                else
                {
                    plan.Installments.Add(new Installment
                    {
                        InstallmentNumber = item.InstallmentNumber,
                        Amount = item.Amount,
                        DueDate = item.DueDate.Date,
                        Description = item.Description?.Trim(),

                        // Yeni taksiti ödeme planının eğitim dönemine bağlar.
                        AcademicPeriodId = plan.AcademicPeriodId
                    });
                }
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["Success"] =
                "Ödeme planı ve taksitler başarıyla güncellendi.";

            return RedirectToAction(nameof(Index), new
            {
                academicPeriodId = plan.AcademicPeriodId
            });
        }

        // Ödeme planını güvenli şekilde siler.
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // Finansal kayıtların bütünlüğünü korur.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            // Silinecek ödeme planını bulur.
            var plan = await _context.StudentPaymentPlans
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
                return NotFound();

            var academicPeriodId = plan.AcademicPeriodId;

            // Silinmiş öğrencilerin finansal kayıtlarını korur.
            if (!plan.StudentId.HasValue)
            {
                TempData["Error"] =
                    "Silinmiş öğrenciye ait ödeme planı silinemez.";

                return RedirectToAction(nameof(Index), new
                {
                    academicPeriodId
                });
            }

            // Ödeme planına bağlı tahsilat olup olmadığını kontrol eder.
            var hasPayments = await _context.Payments
                .AnyAsync(p => p.StudentPaymentPlanId == id);

            if (hasPayments)
            {
                TempData["Error"] =
                    "Tahsilat kaydı bulunan ödeme planı silinemez.";

                return RedirectToAction(nameof(Index), new
                {
                    academicPeriodId
                });
            }

            // Ödeme planına bağlı taksit olup olmadığını kontrol eder.
            var hasInstallments = await _context.Installments
                .AnyAsync(i => i.StudentPaymentPlanId == id);

            if (hasInstallments)
            {
                TempData["Error"] =
                    "Taksit kaydı bulunan ödeme planı silinemez.";

                return RedirectToAction(nameof(Index), new
                {
                    academicPeriodId
                });
            }

            // Ödeme planını veritabanından kaldırır.
            _context.StudentPaymentPlans.Remove(plan);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["Success"] =
                "Ödeme planı başarıyla silindi.";

            return RedirectToAction(nameof(Index), new
            {
                academicPeriodId
            });
        }

        // Öğrenci bilgilerini ödeme planında saklar.
        private static void CopyStudentInformation(
            StudentPaymentPlan plan,
            Student student)
        {
            // Önceki sınıf bilgisinin başka bir öğrenciye aktarılmasını engeller.
            var previousClassroomName =
                plan.OriginalStudentId == student.Id
                    ? plan.StudentClassroomName
                    : null;

            plan.OriginalStudentId = student.Id;
            plan.StudentFirstName = student.FirstName;
            plan.StudentLastName = student.LastName;
            plan.StudentPhoneNumber = student.PhoneNumber;
            plan.StudentEducationType = student.EducationType;

            // Sınıf silinmişse önceden saklanan sınıf adını korur.
            plan.StudentClassroomName =
                student.Classroom?.Name ?? previousClassroomName;

            plan.ParentFullName = student.ParentFullName;
            plan.ParentPhoneNumber = student.ParentPhoneNumber;
        }

        // Eğitim dönemine ait öğrenci seçim listesini hazırlar.
        private async Task LoadStudentOptionsAsync(
            StudentPaymentPlanViewModel model,
            int academicPeriodId)
        {
            model.StudentOptions = await _context.Students
                .AsNoTracking()
                .Where(s => s.AcademicPeriodId == academicPeriodId)
                .OrderBy(s => s.FirstName)
                .ThenBy(s => s.LastName)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.FirstName + " " + s.LastName
                })
                .ToListAsync();
        }
    }
}
