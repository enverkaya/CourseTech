
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.User
{
    public class UserCreateViewModel
    {
        // Oluşturulacak kullanıcının adı
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        // Oluşturulacak kullanıcının soyadı
        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        // Sisteme giriş için kullanılacak benzersiz kullanıcı adı
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter olmalıdır.")]
        [RegularExpression(@"^[a-zA-Z0-9._@+-]+$", ErrorMessage = "Kullanıcı adı geçersiz karakter içeriyor.")]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        // Kullanıcının giriş şifresi
        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        // Kullanıcının şifresini tekrar girmesini sağlar
        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
        [Display(Name = "Şifre Tekrar")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Kullanıcıya atanacak rol
        // Controller yalnızca Manager ve Staff rollerini kabul edecek
        [Required(ErrorMessage = "Rol seçimi zorunludur.")]
        [Display(Name = "Rol")]
        public string Role { get; set; } = string.Empty;

        // Yeni kullanıcının aktif olup olmayacağını belirtir
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
