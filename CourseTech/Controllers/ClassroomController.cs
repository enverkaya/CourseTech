using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.Classroom;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CourseTech.Controllers
{
    // Sınıf yönetimi işlemlerini gerçekleştirir.
    [Authorize(Roles = "Admin,Manager")]
    public class ClassroomController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClassroomController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Sınıfları eğitim dönemine göre arayarak listeler.
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            int page = 1,
            int? academicPeriodId = null)
        {
            page = Math.Max(1, page);

            const int pageSize = 10;

            // Dönem seçilmemişse aktif eğitim dönemini kullanır.
            if (!academicPeriodId.HasValue)
            {
                academicPeriodId = await _context.AcademicPeriods
                    .AsNoTracking()
                    .Where(p => p.IsActive)
                    .Select(p => (int?)p.Id)
                    .FirstOrDefaultAsync();
            }

            // Sadece seçilen eğitim döneminin sınıflarını getirir.
            var query = _context.Classrooms
                .AsNoTracking()
                .Where(c => c.AcademicPeriodId == academicPeriodId);

            // Sınıf adına ve açıklamasına göre arama yapar.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(c =>
                    c.Name.Contains(searchTerm) ||
                    (c.Description != null &&
                     c.Description.Contains(searchTerm)));
            }

            // Sayfalama bilgilerini hesaplar.
            var totalCount = await query.CountAsync();

            var totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            page = Math.Min(page, totalPages);

            // İstenen sayfadaki sınıfları getirir.
            var classrooms = await query
                .OrderBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ClassroomViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Capacity = c.Capacity,
                    Description = c.Description,
                    IsActive = c.IsActive
                })
                .ToListAsync();

            // Eğitim dönemlerini seçim listesine yükler.
            ViewBag.AcademicPeriods = await _context.AcademicPeriods
                .AsNoTracking()
                .OrderByDescending(p => p.IsActive)
                .ThenByDescending(p => p.StartDate)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name + (p.IsActive ? " (Aktif)" : ""),
                    Selected = p.Id == academicPeriodId
                })
                .ToListAsync();

            ViewBag.AcademicPeriodId = academicPeriodId;

            // Liste sayfasının bilgilerini hazırlar.
            var model = new ClassroomListViewModel
            {
                Classrooms = classrooms,
                SearchTerm = searchTerm,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return View(model);
        }

        // Sınıfın detaylarını ve ilişkili kayıtlarını getirir.
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            // Sınıfı eğitim dönemi, öğretmenleri ve öğrencileriyle getirir.
            var classroom = await _context.Classrooms
                .AsNoTracking()
                .Include(c => c.AcademicPeriod)
                .Include(c => c.ClassTeacher)
                .Include(c => c.Teachers)
                .Include(c => c.Students)
                .AsSplitQuery()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classroom == null)
                return NotFound();

            // Sınıfın ait olduğu eğitim dönemi.
            ViewBag.AcademicPeriodId = classroom.AcademicPeriodId;
            ViewBag.AcademicPeriodName = classroom.AcademicPeriod.Name;

            // Entity bilgilerini detay ViewModel'ine aktarır.
            var model = new ClassroomDetailsViewModel
            {
                Id = classroom.Id,
                Name = classroom.Name,
                Capacity = classroom.Capacity,
                Description = classroom.Description,
                IsActive = classroom.IsActive,

                // Sınıfa kayıtlı öğrenci sayısı.
                StudentCount = classroom.Students.Count,

                // Sınıf öğretmeni silinmiş veya atanmamış olabilir.
                ClassTeacher = classroom.ClassTeacher == null
                    ? null
                    : new ClassroomTeacherViewModel
                    {
                        Id = classroom.ClassTeacher.Id,
                        FullName = classroom.ClassTeacher.FullName,
                        Branch = classroom.ClassTeacher.Branch,
                        PhoneNumber = classroom.ClassTeacher.PhoneNumber
                    },

                // Sınıfa atanmış ders öğretmenleri.
                Teachers = classroom.Teachers
                    .OrderBy(t => t.FullName)
                    .Select(t => new ClassroomTeacherViewModel
                    {
                        Id = t.Id,
                        FullName = t.FullName,
                        Branch = t.Branch,
                        PhoneNumber = t.PhoneNumber
                    })
                    .ToList(),

                // Sınıfa kayıtlı öğrenciler.
                Students = classroom.Students
                    .OrderBy(s => s.FirstName)
                    .ThenBy(s => s.LastName)
                    .Select(s => new ClassroomStudentViewModel
                    {
                        Id = s.Id,
                        FirstName = s.FirstName,
                        LastName = s.LastName,
                        PhoneNumber = s.PhoneNumber,
                        EducationType = s.EducationType
                    })
                    .ToList()
            };

            return View(model);
        }

        // Yeni sınıf oluşturma sayfasını açar.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Aktif eğitim dönemini getirir.
            var activePeriod = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IsActive);

            // Aktif eğitim dönemi olmadan sınıf oluşturulamaz.
            if (activePeriod == null)
            {
                TempData["Error"] =
                    "Sınıf oluşturmak için aktif bir eğitim dönemi bulunmalıdır.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.AcademicPeriodId = activePeriod.Id;
            ViewBag.AcademicPeriodName = activePeriod.Name;

            var model = new ClassroomViewModel();

            // Aktif öğretmenleri seçim listesine yükler.
            await PopulateTeacherOptions(model);

            return View(model);
        }

        // Yeni sınıfı aktif eğitim dönemine kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ClassroomViewModel model)
        {
            // Kayıt sırasında eğitim döneminin değiştirilmesini önler.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // Aktif eğitim dönemini veritabanından getirir.
            var activePeriod = await _context.AcademicPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IsActive);

            if (activePeriod == null)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Aktif eğitim dönemi bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.AcademicPeriodId = activePeriod.Id;
            ViewBag.AcademicPeriodName = activePeriod.Name;

            // Seçilen öğretmenlerin ID değerlerini tekilleştirir.
            var selectedTeacherIds =
                (model.SelectedTeacherIds ?? new List<int>())
                .Distinct()
                .ToList();

            // Yeni sınıf oluşturulurken sınıf öğretmeni zorunludur.
            if (!model.ClassTeacherId.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.ClassTeacherId),
                    "Sınıf öğretmeni seçilmelidir.");
            }
            else
            {
                // Sınıf öğretmenini ders öğretmenlerine de ekler.
                selectedTeacherIds.Add(model.ClassTeacherId.Value);

                selectedTeacherIds = selectedTeacherIds
                    .Distinct()
                    .ToList();
            }

            // Seçilen aktif öğretmenleri getirir.
            var teachers = await _context.Teachers
                .Where(t =>
                    selectedTeacherIds.Contains(t.Id) &&
                    t.IsActive)
                .ToListAsync();

            // Geçersiz öğretmen seçimlerini kontrol eder.
            if (teachers.Count != selectedTeacherIds.Count)
            {
                ModelState.AddModelError(
                    nameof(model.SelectedTeacherIds),
                    "Seçilen öğretmenlerden biri bulunamadı veya aktif değil.");
            }

            // Hatalı formda seçim listelerini yeniden yükler.
            if (!ModelState.IsValid)
            {
                await transaction.RollbackAsync();

                await PopulateTeacherOptions(model);

                return View(model);
            }

            // Yeni sınıf bilgilerini hazırlar.
            var classroom = new Classroom
            {
                Name = model.Name.Trim(),
                Capacity = model.Capacity,
                Description = model.Description?.Trim(),
                IsActive = true,

                // Sınıfın ait olduğu eğitim dönemi.
                AcademicPeriodId = activePeriod.Id,

                // Sınıf öğretmeni ve ders öğretmenleri.
                ClassTeacherId = model.ClassTeacherId,
                Teachers = teachers
            };

            _context.Classrooms.Add(classroom);

            try
            {
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Sınıf kaydedilemedi. Lütfen tekrar deneyiniz.");

                await PopulateTeacherOptions(model);

                return View(model);
            }

            TempData["Success"] =
                "Sınıf ve öğretmen atamaları başarıyla oluşturuldu.";

            return RedirectToAction(
                nameof(Index),
                new { academicPeriodId = activePeriod.Id });
        }

        // Sınıf düzenleme sayfasını açar.
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            // Sınıfı eğitim dönemi ve öğretmenleriyle getirir.
            var classroom = await _context.Classrooms
                .AsNoTracking()
                .Include(c => c.AcademicPeriod)
                .Include(c => c.Teachers)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classroom == null)
                return NotFound();

            ViewBag.AcademicPeriodId = classroom.AcademicPeriodId;
            ViewBag.AcademicPeriodName = classroom.AcademicPeriod.Name;

            // Mevcut sınıf bilgilerini ViewModel'e aktarır.
            var model = new ClassroomViewModel
            {
                Id = classroom.Id,
                Name = classroom.Name,
                Capacity = classroom.Capacity,
                Description = classroom.Description,
                IsActive = classroom.IsActive,
                ClassTeacherId = classroom.ClassTeacherId,

                SelectedTeacherIds = classroom.Teachers
                    .Select(t => t.Id)
                    .ToList()
            };

            // Mevcut öğretmenlerin kimliklerini belirler.
            var existingTeacherIds = classroom.Teachers
                .Select(t => t.Id)
                .ToList();

            if (classroom.ClassTeacherId.HasValue)
            {
                existingTeacherIds.Add(
                    classroom.ClassTeacherId.Value);
            }

            // Aktif öğretmenleri ve mevcut atanmış öğretmenleri yükler.
            await PopulateTeacherOptions(
                model,
                existingTeacherIds);

            return View(model);
        }

        // Sınıf bilgilerini ve öğretmen atamalarını günceller.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ClassroomViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // Güncellenecek sınıfı mevcut ilişkileriyle getirir.
            var existingClassroom = await _context.Classrooms
                .Include(c => c.AcademicPeriod)
                .Include(c => c.Teachers)
                .Include(c => c.Students)
                .AsSplitQuery()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (existingClassroom == null)
                return NotFound();

            ViewBag.AcademicPeriodId =
                existingClassroom.AcademicPeriodId;

            ViewBag.AcademicPeriodName =
                existingClassroom.AcademicPeriod.Name;

            // Mevcut öğretmenlerin kimliklerini belirler.
            var existingTeacherIds = existingClassroom.Teachers
                .Select(t => t.Id)
                .ToList();

            if (existingClassroom.ClassTeacherId.HasValue)
            {
                existingTeacherIds.Add(
                    existingClassroom.ClassTeacherId.Value);
            }

            // Formdan gelen öğretmen kimliklerini tekilleştirir.
            var selectedTeacherIds =
                (model.SelectedTeacherIds ?? new List<int>())
                .Distinct()
                .ToList();

            // Düzenleme sırasında sınıf öğretmeni zorunlu değildir.
            // Öğretmeni silinen sınıflar düzenlenebilir.
            if (model.ClassTeacherId.HasValue)
            {
                selectedTeacherIds.Add(model.ClassTeacherId.Value);

                selectedTeacherIds = selectedTeacherIds
                    .Distinct()
                    .ToList();
            }

            // Kapasitenin öğrenci sayısından az olmasını engeller.
            if (model.Capacity < existingClassroom.Students.Count)
            {
                ModelState.AddModelError(
                    nameof(model.Capacity),
                    "Kapasite mevcut öğrenci sayısından az olamaz.");
            }

            // Aktif öğretmenler ve daha önce atanmış öğretmenler seçilebilir.
            // Yeni bir pasif öğretmen ataması yapılamaz.
            var teachers = await _context.Teachers
                .Where(t =>
                    selectedTeacherIds.Contains(t.Id) &&
                    (t.IsActive || existingTeacherIds.Contains(t.Id)))
                .ToListAsync();

            // Geçersiz öğretmen seçimlerini kontrol eder.
            if (teachers.Count != selectedTeacherIds.Count)
            {
                ModelState.AddModelError(
                    nameof(model.SelectedTeacherIds),
                    "Seçilen öğretmenlerden biri bulunamadı veya aktif değil.");
            }

            if (!ModelState.IsValid)
            {
                await transaction.RollbackAsync();

                await PopulateTeacherOptions(
                    model,
                    existingTeacherIds);

                return View(model);
            }

            // Sınıfın temel bilgilerini günceller.
            existingClassroom.Name = model.Name.Trim();
            existingClassroom.Capacity = model.Capacity;
            existingClassroom.Description = model.Description?.Trim();
            existingClassroom.IsActive = model.IsActive;

            // Sınıf öğretmeni güncellenir.
            existingClassroom.ClassTeacherId = model.ClassTeacherId;

            // AcademicPeriodId değiştirilmez.
            // Sınıf kendi eğitim döneminde kalır.

            // Önceki ders öğretmeni atamalarını kaldırır.
            existingClassroom.Teachers.Clear();

            // Yeni ders öğretmeni atamalarını ekler.
            foreach (var teacher in teachers)
            {
                existingClassroom.Teachers.Add(teacher);
            }

            try
            {
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Sınıf bilgileri güncellenemedi.");

                await PopulateTeacherOptions(
                    model,
                    existingTeacherIds);

                return View(model);
            }

            TempData["Success"] =
                "Sınıf bilgileri ve öğretmen atamaları güncellendi.";

            return RedirectToAction(
                nameof(Index),
                new
                {
                    academicPeriodId =
                        existingClassroom.AcademicPeriodId
                });
        }

        // Sınıf silme onay sayfasını açar.
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            // Ayrı bir silme görünümü yoktur; GET isteği sınıf detayına gider.
            // Silme yalnızca listedeki onaylı POST formundan gerçekleştirilir.
            return RedirectToAction(nameof(Details), new { id });
        }

        // Sınıfı ve sınıfa ait bağlantıları kaldırır.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var classroom = await _context.Classrooms
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classroom == null)
                return NotFound();

            // Silme sonrasında ilgili döneme geri dönmek için saklanır.
            var academicPeriodId = classroom.AcademicPeriodId;

            // Öğrencilerin sınıf bağlantıları SetNull ile kaldırılır.
            // Öğretmen atamaları otomatik olarak kaldırılır.
            // Öğrenci ve öğretmen kayıtları korunur.
            _context.Classrooms.Remove(classroom);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Sınıf silinemedi. Lütfen tekrar deneyiniz.";

                return RedirectToAction(
                    nameof(Index),
                    new { academicPeriodId });
            }

            TempData["Success"] =
                "Sınıf başarıyla silindi.";

            return RedirectToAction(
                nameof(Index),
                new { academicPeriodId });
        }

        // Öğretmenleri seçim listesine yükler.
        private async Task PopulateTeacherOptions(
            ClassroomViewModel model,
            List<int>? existingTeacherIds = null)
        {
            existingTeacherIds ??= new List<int>();

            // Öğretmenler eğitim döneminden bağımsızdır.
            // Mevcut pasif öğretmen atamaları korunabilir.
            model.TeacherOptions = await _context.Teachers
                .AsNoTracking()
                .Where(t =>
                    t.IsActive ||
                    existingTeacherIds.Contains(t.Id))
                .OrderBy(t => t.FullName)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),

                    Text = t.FullName + " - " + t.Branch +
                           (t.IsActive ? "" : " (Pasif)")
                })
                .ToListAsync();
        }
    }
}
