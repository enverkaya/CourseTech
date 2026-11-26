
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.User
{
    public class UserViewModel
    {
        // Kullanıcının Identity tarafından oluşturulan kimlik numarası
        public string Id { get; set; } = string.Empty;

        // Kullanıcının adı
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        // Kullanıcının soyadı
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        // Kullanıcının sisteme giriş yaparken kullandığı kullanıcı adı
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        // Kullanıcının sistemde sahip olduğu rol
        [Display(Name = "Rol")]
        public string Role { get; set; } = string.Empty;

        // Kullanıcının hesabının aktif olup olmadığını belirtir
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        // Kullanıcı hesabının oluşturulduğu tarih ve saat (UTC)
        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; }

        // Kullanıcının Admin hesabı olup olmadığını belirtir
        // Admin hesabının silinmesi, pasifleştirilmesi ve rolünün değiştirilmesi engellenecek
        public bool IsAdmin { get; set; }
    }
}
