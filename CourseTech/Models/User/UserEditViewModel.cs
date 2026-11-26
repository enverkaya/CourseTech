
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.User
{
    public class UserEditViewModel
    {
        // Düzenlenecek kullanıcının Identity kimliği
        [Required(ErrorMessage = "Kullanıcı kimliği zorunludur.")]
        public string Id { get; set; } = string.Empty;

        // Kullanıcının adı
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        // Kullanıcının soyadı
        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        // Kullanıcının sisteme giriş yaparken kullandığı kullanıcı adı
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter olmalıdır.")]
        [RegularExpression(@"^[a-zA-Z0-9._@+-]+$", ErrorMessage = "Kullanıcı adı geçersiz karakter içeriyor.")]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        // Kullanıcının sistemde sahip olacağı rol
        // Admin rolü Controller tarafında korunacak
        [Required(ErrorMessage = "Rol seçimi zorunludur.")]
        [Display(Name = "Rol")]
        public string Role { get; set; } = string.Empty;

        // Kullanıcı hesabının aktif olup olmadığını belirtir
        // Admin hesabı Controller tarafında pasifleştirilemeyecek
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
