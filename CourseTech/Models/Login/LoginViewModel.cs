using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.Login
{
    public class LoginViewModel
    {
        // Kullanıcının sisteme giriş yaparken kullanacağı kullanıcı adı.
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(256, ErrorMessage = "Kullanıcı adı en fazla 256 karakter olabilir.")]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        // Kullanıcının sisteme giriş yaparken kullanacağı şifre.
        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(256, ErrorMessage = "Şifre en fazla 256 karakter olabilir.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        // Kullanıcının oturumunun kalıcı olup olmayacağını belirler.
        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
