
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Kullanıcı yönetimi işlemlerine yalnızca Admin erişebilir.
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        // Identity kullanıcı işlemlerini yönetir.
        private readonly UserManager<ApplicationUser> _userManager;

        // Identity oturum ve şifre doğrulama işlemlerini yönetir.
        private readonly SignInManager<ApplicationUser> _signInManager;

        // Kullanıcı ve rol güncellemelerini tek veritabanı işlemi olarak yürütür.
        private readonly ApplicationDbContext _context;

        // Controller için gerekli servisleri alır.
        public UserController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        // Sistemde kayıtlı kullanıcıları listeler.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Kullanıcıları oluşturulma tarihine göre sıralar.
            var users = await _userManager.Users
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            var model = new List<UserViewModel>();

            // Her kullanıcının Identity rolünü öğrenir.
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new UserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? string.Empty,
                    IsActive = user.IsActive,
                    CreatedDate = user.CreatedDate,
                    IsAdmin = roles.Contains("Admin")
                });
            }

            return View(model);
        }

        // Yeni kullanıcı oluşturma sayfasını gösterir.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserCreateViewModel());
        }

        // Yeni Manager veya Staff hesabı oluşturur.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            // Form doğrulamasını kontrol eder.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Admin rolünün form değiştirilerek atanmasını engeller.
            if (model.Role != "Manager" && model.Role != "Staff")
            {
                ModelState.AddModelError(nameof(model.Role),
                    "Yalnızca Yönetici veya Personel rolü seçilebilir.");

                return View(model);
            }

            // Kullanıcı adının başka hesapta kullanılmasını engeller.
            var existingUser = await _userManager.FindByNameAsync(model.UserName);

            if (existingUser != null)
            {
                ModelState.AddModelError(nameof(model.UserName),
                    "Bu kullanıcı adı zaten kullanılıyor.");

                return View(model);
            }

            // Yeni kullanıcı bilgilerini hazırlar.
            var user = new ApplicationUser
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                UserName = model.UserName.Trim(),
                IsActive = model.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            // Kullanıcı ve rol atamasını birlikte kalıcı hale getirir.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            // Kullanıcıyı Identity üzerinden oluşturur.
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            // Yeni kullanıcıya seçilen rolü atar.
            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);

            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            await transaction.CommitAsync();

            TempData["SuccessMessage"] = "Kullanıcı başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }

        // Kullanıcı düzenleme sayfasını gösterir.
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            // Düzenlenecek kullanıcıyı bulur.
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);

            // Kullanıcı bilgilerini ViewModel'e aktarır.
            var model = new UserEditViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName ?? string.Empty,
                Role = roles.FirstOrDefault() ?? string.Empty,
                IsActive = user.IsActive
            };

            return View(model);
        }

        // Kullanıcı bilgilerini günceller.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kullanıcıyı veritabanından yeniden bulur.
            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            bool isAdmin = roles.Contains("Admin");

            // Admin hesabının rolünün değiştirilmesini ve pasifleştirilmesini engeller.
            if (isAdmin)
            {
                if (model.Role != "Admin" || !model.IsActive)
                {
                    return BadRequest("Admin hesabının rolü veya aktiflik durumu değiştirilemez.");
                }
            }
            else
            {
                // Admin olmayan hesaplara Admin rolü verilmesini engeller.
                if (model.Role != "Manager" && model.Role != "Staff")
                {
                    ModelState.AddModelError(nameof(model.Role),
                        "Yalnızca Yönetici veya Personel rolü seçilebilir.");

                    return View(model);
                }
            }

            // Kullanıcı adı başka bir hesaba ait mi kontrol eder.
            var existingUser = await _userManager.FindByNameAsync(model.UserName);

            if (existingUser != null && existingUser.Id != user.Id)
            {
                ModelState.AddModelError(nameof(model.UserName),
                    "Bu kullanıcı adı zaten kullanılıyor.");

                return View(model);
            }

            bool wasActive = user.IsActive;

            // Temel kullanıcı bilgisi, rol ve güvenlik damgası birlikte başarılı
            // olmadığı sürece hiçbir değişikliğin kalıcı olmamasını sağlar.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            // Kullanıcının temel bilgilerini günceller.
            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.UserName = model.UserName.Trim();

            // Admin hesabının aktiflik durumunu değiştirmez.
            if (!isAdmin)
            {
                user.IsActive = model.IsActive;
            }

            // Değişiklikleri Identity üzerinden kaydeder.
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            // Admin dışındaki kullanıcıların rolünü gerektiğinde değiştirir.
            if (!isAdmin)
            {
                var currentRole = roles.FirstOrDefault();
                var roleChanged = currentRole != model.Role;

                if (roleChanged)
                {
                    // Önce yeni rolü atar.
                    var addRoleResult = await _userManager.AddToRoleAsync(
                        user, model.Role);

                    if (!addRoleResult.Succeeded)
                    {
                        foreach (var error in addRoleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }

                        return View(model);
                    }

                    // Eski Manager/Staff rolünü kaldırır.
                    var oldRoles = roles
                        .Where(x => x == "Manager" || x == "Staff")
                        .ToList();

                    if (oldRoles.Count > 0)
                    {
                        var removeRoleResult = await _userManager.RemoveFromRolesAsync(
                            user, oldRoles);

                        if (!removeRoleResult.Succeeded)
                        {
                            foreach (var error in removeRoleResult.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }

                            return View(model);
                        }
                    }

                }

                // Rol değişikliği veya pasifleştirme oturumları geçersiz kılar.
                // İkisi birlikte yapıldığında damgayı aynı işlemde bir kez yeniler.
                if (roleChanged || (wasActive && !user.IsActive))
                {
                    var stampResult =
                        await _userManager.UpdateSecurityStampAsync(user);

                    if (!stampResult.Succeeded)
                    {
                        foreach (var error in stampResult.Errors)
                        {
                            ModelState.AddModelError(
                                string.Empty,
                                error.Description);
                        }

                        return View(model);
                    }
                }
            }

            await transaction.CommitAsync();

            TempData["SuccessMessage"] = "Kullanıcı başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Kullanıcı hesabını siler.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            // Admin hesabının silinmesini engeller.
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return BadRequest("Admin hesabı silinemez.");
            }

            // Yalnızca Manager veya Staff hesabının silinmesine izin verir.
            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Any(x => x == "Manager" || x == "Staff"))
            {
                return BadRequest("Bu kullanıcı hesabı silinemez.");
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Kullanıcı silinemedi.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Kullanıcı başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        // Şifre sıfırlama sayfasını gösterir.
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return View(new UserResetPasswordViewModel
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty
            });
        }

        // Kullanıcının şifresini Identity üzerinden sıfırlar.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            UserResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
            {
                return NotFound();
            }

            // Admin yalnızca kendi Admin hesabının şifresini sıfırlayabilir.
            bool targetIsAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (targetIsAdmin)
            {
                var currentAdmin = await _userManager.GetUserAsync(User);

                if (currentAdmin == null || currentAdmin.Id != user.Id)
                {
                    return Forbid();
                }
            }

            // Identity üzerinden tek kullanımlık şifre sıfırlama token'ı oluşturur.
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Yeni şifreyi Identity kurallarına göre günceller.
            var result = await _userManager.ResetPasswordAsync(
                user, token, model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                model.UserName = user.UserName ?? string.Empty;
                return View(model);
            }

            // Şifre sıfırlama mevcut oturumların güvenlik damgasını değiştirir.
            // Admin kendi şifresini sıfırladıysa mevcut oturumundan çıkış yapar.
            var currentUserId = _userManager.GetUserId(User);

            if (currentUserId == user.Id)
            {
                await _signInManager.SignOutAsync();

                TempData["SuccessMessage"] = "Şifreniz değiştirildi. Yeniden giriş yapınız.";

                return RedirectToAction("Login", "Account");
            }

            TempData["SuccessMessage"] = "Kullanıcının şifresi başarıyla sıfırlandı.";

            return RedirectToAction(nameof(Index));
        }
    }
}
