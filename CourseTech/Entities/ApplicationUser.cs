using Microsoft.AspNetCore.Identity;

namespace CourseTech.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Kullanıcının adı
        public string FirstName { get; set; } = string.Empty;

        // Kullanıcının soyadı
        public string LastName { get; set; } = string.Empty;

        // Kullanıcı hesabının oluşturulduğu tarih ve saat
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Kullanıcının aktif olup olmadığını belirtir
        public bool IsActive { get; set; } = true;
    }
}