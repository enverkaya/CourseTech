using CourseTech.Data;
using CourseTech.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Dashboard sayfasına yalnızca yetkili kullanıcılar erişebilir.
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ApplicationDbContext _context;

        // Dashboard servisini ve veritabanı bağlantısını
        // Controller içerisine aktarır.
        public DashboardController(
            IDashboardService dashboardService,
            ApplicationDbContext context)
        {
            _dashboardService = dashboardService;
            _context = context;
        }

        // Seçilen eğitim dönemine ait Dashboard bilgilerini gösterir.
        [HttpGet]
        public async Task<IActionResult> Index(
            int? academicPeriodId,
            CancellationToken cancellationToken)
        {
            // Kullanıcının Admin rolünde olup olmadığını kontrol eder.
            var isAdmin = User.IsInRole("Admin");

            // Öğretmen bilgilerini yalnızca Admin ve Manager görebilir.
            var canViewTeachers =
                isAdmin || User.IsInRole("Manager");

            // Seçilen eğitim döneminin geçerli olup olmadığını kontrol eder.
            if (academicPeriodId.HasValue)
            {
                var periodExists = await _context.AcademicPeriods
                    .AsNoTracking()
                    .AnyAsync(
                        period => period.Id == academicPeriodId.Value,
                        cancellationToken);

                // Geçersiz dönem seçilmişse aktif döneme yönlendirir.
                if (!periodExists)
                {
                    TempData["Error"] =
                        "Seçilen eğitim dönemi bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }
            }

            // Dashboard bilgilerini servis üzerinden getirir.
            // Dönem seçilmemişse servis aktif eğitim dönemini kullanır.
            var model = await _dashboardService.GetDashboardAsync(
                canViewTeachers,
                isAdmin,
                academicPeriodId,
                cancellationToken);

            // Eğitim dönemlerini seçim kutusu için hazırlar.
            // Aktif dönem en üstte, diğer dönemler tarih sırasına
            // göre yeniden eskiye doğru listelenir.
            ViewBag.AcademicPeriods = await _context.AcademicPeriods
                .AsNoTracking()
                .OrderByDescending(period => period.IsActive)
                .ThenByDescending(period => period.StartDate)
                .ThenByDescending(period => period.Id)
                .Select(period => new SelectListItem
                {
                    Value = period.Id.ToString(),

                    Text = period.Name +
                        (period.IsActive ? " (Aktif)" : ""),

                    Selected = period.Id == model.AcademicPeriodId
                })
                .ToListAsync(cancellationToken);

            // Seçilen eğitim döneminin kimliğini View'a aktarır.
            ViewBag.AcademicPeriodId = model.AcademicPeriodId;

            // Hazırlanan Dashboard modelini View'a gönderir.
            return View(model);
        }
    }
}