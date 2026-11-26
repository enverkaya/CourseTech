
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.User
{
    public class UserResetPasswordViewModel
    {
        // Şifresi sıfırlanacak kullanıcının Identity kimliği
        [Required(ErrorMessage = "Kullanıcı kimliği zorunludur.")]
        public string Id { get; set; } = string.Empty;

        // Şifresi sıfırlanacak kullanıcının kullanıcı adı
        // Ekranda bilgi amaçlı gösterilecek, veritabanından alınacak
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        // Kullanıcı için belirlenecek yeni şifre
        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Şifre en az 8, en fazla 100 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni Şifre")]
        public string NewPassword { get; set; } = string.Empty;

        // Yeni şifrenin doğru girildiğini kontrol eder
        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifreler eşleşmiyor.")]
        [Display(Name = "Yeni Şifre Tekrar")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
