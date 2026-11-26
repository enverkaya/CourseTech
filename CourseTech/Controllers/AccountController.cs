using CourseTech.Entities;
using CourseTech.Models.Login;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CourseTech.Controllers
{
    public class AccountController : Controller
    {
        // Identity kullanıcı işlemlerini yönetir.
        private readonly UserManager<ApplicationUser> _userManager;

        // Identity giriş ve çıkış işlemlerini yönetir.
        private readonly SignInManager<ApplicationUser> _signInManager;

        // Controller için gerekli servisleri alır.
        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // Giriş sayfasını gösterir.
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            // Giriş yapmış kullanıcıyı tekrar giriş ekranına göndermez.
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View(new LoginViewModel());
        }

        // Kullanıcının giriş bilgilerini kontrol eder.
        // Aynı IP adresinden yapılan giriş isteklerini sınırlandırır.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Form doğrulaması başarısızsa giriş ekranını tekrar gösterir.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kullanıcıyı kullanıcı adına göre bulur.
            var user = await _userManager.FindByNameAsync(model.UserName);

            // Kullanıcı bulunamadığında genel hata mesajı gösterir.
            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcı adı veya şifre hatalı.");

                return View(model);
            }

            // Pasif kullanıcıların sisteme girişini engeller.
            if (!user.IsActive)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcı adı veya şifre hatalı.");

                return View(model);
            }

            // Kullanıcının Admin, Manager veya Staff rolüne sahip olup olmadığını kontrol eder.
            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Any(role =>
                role == "Admin" ||
                role == "Manager" ||
                role == "Staff"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu hesaba giriş yetkisi tanımlanmamış.");

                return View(model);
            }

            // Şifreyi kontrol eder ve hatalı girişleri Identity üzerinden sayar.
            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            // Giriş başarılıysa yönetim paneline yönlendirir.
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            // Hesap kilitliyse kullanıcıya bilgi verir.
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hesabınız geçici olarak kilitlendi. 5 dakika sonra tekrar deneyiniz.");

                return View(model);
            }

            // İki aşamalı doğrulama gerekiyorsa girişe izin vermez.
            if (result.RequiresTwoFactor)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu hesap için ek doğrulama gereklidir.");

                return View(model);
            }

            // Diğer başarısız girişlerde genel hata mesajı gösterir.
            ModelState.AddModelError(
                string.Empty,
                "Kullanıcı adı veya şifre hatalı.");

            return View(model);
        }

        // Profili yalnızca oturum sahibinin Identity hesabından okur.
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.IsActive)
                return await SignOutInactiveAccountAsync();

            var roles = await _userManager.GetRolesAsync(user);
            return View(new AccountProfileViewModel(
                $"{user.FirstName} {user.LastName}".Trim(),
                user.UserName ?? string.Empty,
                string.Join(", ", roles)));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ChangePassword()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.IsActive)
                return await SignOutInactiveAccountAsync();

            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Staff")]
        [ValidateAntiForgeryToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.IsActive)
                return await SignOutInactiveAccountAsync();

            if (!ModelState.IsValid)
                return View(model);

            // Identity mevcut şifreyi doğrular, parola kurallarını uygular ve damgayı yeniler.
            var result = await _userManager.ChangePasswordAsync(
                user, model.CurrentPassword, model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    if (error.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
                        ModelState.AddModelError(nameof(model.CurrentPassword), "Mevcut şifreniz hatalı.");
                    else if (error.Code.StartsWith("Password", StringComparison.Ordinal))
                        ModelState.AddModelError(nameof(model.NewPassword), "Yeni şifre belirtilen güvenlik kurallarını karşılamıyor.");
                    else
                        ModelState.AddModelError(string.Empty, "Şifre güncellenemedi. Lütfen tekrar deneyiniz.");
                }

                return View(model);
            }

            // Şifreyi değiştiren oturum da yeni şifreyle tekrar açılmalıdır.
            await _signInManager.SignOutAsync();
            TempData["SuccessMessage"] = "Şifreniz değiştirildi. Yeni şifrenizle giriş yapınız.";
            return RedirectToAction(nameof(Login));
        }

        private async Task<IActionResult> SignOutInactiveAccountAsync()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        // Kullanıcının oturumunu güvenli şekilde sonlandırır.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Identity oturum çerezini temizler.
            await _signInManager.SignOutAsync();

            // Kullanıcıyı giriş ekranına yönlendirir.
            return RedirectToAction(nameof(Login));
        }

        // Yetkisiz erişim sayfasını gösterir.
        [HttpGet]
        [Authorize]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
