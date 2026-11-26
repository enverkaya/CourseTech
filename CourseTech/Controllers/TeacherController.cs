
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.Teacher;
using CourseTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;

        // Veritabanı ve görsel servislerini Controller'a aktarır.
        public TeacherController(
            ApplicationDbContext context,
            IImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        // Öğretmenleri arama ve sayfalama ile listeler.
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            int page = 1)
        {
            const int pageSize = 10;

            if (page < 1)
                page = 1;

            searchTerm = searchTerm?.Trim();

            var query = _context.Teachers
                .AsNoTracking()
                .AsQueryable();

            // Öğretmen adı veya branşına göre arama yapar.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(t =>
                    t.FullName.Contains(searchTerm) ||
                    t.Branch.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize);

            // İstenen sayfa toplam sayfa sayısını aşarsa son sayfayı açar.
            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            var teachers = await query
                .OrderBy(t => t.FullName)
                .ThenBy(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TeacherViewModel
                {
                    Id = t.Id,
                    FullName = t.FullName,
                    Branch = t.Branch,
                    Description = t.Description,
                    ImageUrl = t.ImageUrl,
                    PhoneNumber = t.PhoneNumber,
                    Email = t.Email,
                    IsActive = t.IsActive,
                    ShowOnWebsite = t.ShowOnWebsite,
                    DisplayOrder = t.DisplayOrder
                })
                .ToListAsync();

            var model = new TeacherListViewModel
            {
                Teachers = teachers,
                SearchTerm = searchTerm,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return View(model);
        }

        // Yeni öğretmen oluşturma formunu açar.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new TeacherViewModel
            {
                IsActive = true,
                ShowOnWebsite = true
            });
        }

        // Yeni öğretmen kaydını oluşturur.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            TeacherViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string? uploadedImageUrl = null;

            // Seçilen fotoğrafı görsel servisiyle yükler.
            if (model.ImageFile != null)
            {
                try
                {
                    uploadedImageUrl = await _imageService.UploadAsync(
                        model.ImageFile,
                        "teachers");
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(
                        nameof(model.ImageFile),
                        ex.Message);

                    return View(model);
                }
            }

            var teacher = new Teacher
            {
                FullName = model.FullName.Trim(),
                Branch = model.Branch.Trim(),
                Description = model.Description?.Trim() ?? string.Empty,
                ImageUrl = uploadedImageUrl ?? string.Empty,
                PhoneNumber = model.PhoneNumber.Trim(),
                Email = string.IsNullOrWhiteSpace(model.Email)
                    ? null
                    : model.Email.Trim(),
                IsActive = model.IsActive,
                ShowOnWebsite = model.ShowOnWebsite,
                DisplayOrder = model.DisplayOrder
            };

            try
            {
                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Kayıt başarısız olursa yeni yüklenen fotoğrafı temizler.
                if (uploadedImageUrl != null)
                    await _imageService.DeleteAsync(uploadedImageUrl);

                throw;
            }

            TempData["SuccessMessage"] =
                "Öğretmen başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        // Öğretmen düzenleme formunu açar.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var teacher = await _context.Teachers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound();

            var model = new TeacherViewModel
            {
                Id = teacher.Id,
                FullName = teacher.FullName,
                Branch = teacher.Branch,
                Description = teacher.Description,
                ImageUrl = teacher.ImageUrl,
                PhoneNumber = teacher.PhoneNumber,
                Email = teacher.Email,
                IsActive = teacher.IsActive,
                ShowOnWebsite = teacher.ShowOnWebsite,
                DisplayOrder = teacher.DisplayOrder
            };

            return View(model);
        }

        // Öğretmen bilgilerini günceller.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            TeacherViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound();

            // Mevcut fotoğraf yolunu veritabanından alır.
            // Formdan gelen ImageUrl değerine güvenilmez.
            model.ImageUrl = teacher.ImageUrl;

            ModelState.Remove(nameof(model.ImageUrl));

            if (!ModelState.IsValid)
                return View(model);

            var oldImageUrl = teacher.ImageUrl;
            string? newImageUrl = null;

            // Yeni fotoğraf seçildiyse yükler.
            if (model.ImageFile != null)
            {
                try
                {
                    newImageUrl = await _imageService.UploadAsync(
                        model.ImageFile,
                        "teachers");
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(
                        nameof(model.ImageFile),
                        ex.Message);

                    return View(model);
                }
            }

            teacher.FullName = model.FullName.Trim();
            teacher.Branch = model.Branch.Trim();
            teacher.Description =
                model.Description?.Trim() ?? string.Empty;
            teacher.PhoneNumber = model.PhoneNumber.Trim();
            teacher.Email = string.IsNullOrWhiteSpace(model.Email)
                ? null
                : model.Email.Trim();
            teacher.IsActive = model.IsActive;
            teacher.ShowOnWebsite = model.ShowOnWebsite;
            teacher.DisplayOrder = model.DisplayOrder;

            // Yeni fotoğraf varsa eski yolun yerine kullanır.
            if (newImageUrl != null)
                teacher.ImageUrl = newImageUrl;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Güncelleme başarısızsa yeni yüklenen dosyayı siler.
                if (newImageUrl != null)
                    await _imageService.DeleteAsync(newImageUrl);

                throw;
            }

            // Veritabanı güncellendikten sonra eski fotoğrafı siler.
            if (newImageUrl != null &&
                !string.IsNullOrWhiteSpace(oldImageUrl))
            {
                await _imageService.DeleteAsync(oldImageUrl);
            }

            TempData["SuccessMessage"] =
                "Öğretmen bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Öğretmenin bilgilerini ve tüm eğitim dönemlerinde
        // görev yaptığı sınıfları gösterir.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var teacher = await _context.Teachers
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TeacherDetailsViewModel
                {
                    Id = t.Id,
                    FullName = t.FullName,
                    Branch = t.Branch,
                    Description = t.Description,
                    ImageUrl = t.ImageUrl,
                    PhoneNumber = t.PhoneNumber,
                    Email = t.Email,
                    IsActive = t.IsActive,
                    ShowOnWebsite = t.ShowOnWebsite,
                    DisplayOrder = t.DisplayOrder,

                    // Aktif dönem öncelikli olmak üzere
                    // öğretmenin tüm sınıflarını listeler.
                    Classrooms = t.Classrooms
                        .OrderByDescending(c => c.AcademicPeriod.IsActive)
                        .ThenByDescending(c => c.AcademicPeriod.StartDate)
                        .ThenBy(c => c.Name)
                        .ThenBy(c => c.Id)
                        .Select(c => new TeacherClassroomViewModel
                        {
                            Id = c.Id,
                            Name = c.Name,
                            Capacity = c.Capacity,
                            StudentCount = c.Students.Count(),

                            IsClassTeacher =
                                c.ClassTeacherId == t.Id,

                            // Sınıfın ait olduğu eğitim dönemi.
                            AcademicPeriodId = c.AcademicPeriodId,
                            AcademicPeriodName = c.AcademicPeriod.Name,
                            IsAcademicPeriodActive = c.AcademicPeriod.IsActive
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (teacher == null)
                return NotFound();

            return View(teacher);
        }
        // Öğretmeni ve sınıf bağlantılarını siler.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // Silinecek öğretmeni veritabanından getirir.
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound();

            // Öğretmenin mevcut fotoğraf yolunu saklar.
            var imageUrl = teacher.ImageUrl;

            // Öğretmeni veritabanından siler.
            // Sorumlu öğretmen bağlantıları SetNull ile kaldırılır.
            // Çoktan çoğa sınıf bağlantıları otomatik olarak silinir.
            _context.Teachers.Remove(teacher);

            await _context.SaveChangesAsync();

            // Veritabanından silindikten sonra öğretmenin fotoğrafını siler.
            if (!string.IsNullOrWhiteSpace(imageUrl))
                await _imageService.DeleteAsync(imageUrl);

            TempData["SuccessMessage"] =
                "Öğretmen başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
