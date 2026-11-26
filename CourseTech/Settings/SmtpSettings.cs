
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Settings
{
    public class SmtpSettings
    {
        // SMTP ayarlarının yapılandırma bölümünün adı
        public const string SectionName = "SmtpSettings";

        // E-posta gönderimi için kullanılacak SMTP sunucusu
        [Required]
        public string Host { get; set; } = string.Empty;

        // SMTP sunucusunun bağlantı portu
        [Range(1, 65535)]
        public int Port { get; set; } = 587;

        // SMTP bağlantısında STARTTLS kullanılıp kullanılmayacağı
        // False olduğunda SSL/TLS bağlantısı kullanılacaktır
        public bool UseStartTls { get; set; } = true;

        // SMTP sunucusunda kimlik doğrulaması için kullanıcı adı
        [Required]
        public string Username { get; set; } = string.Empty;

        // SMTP sunucusunda kimlik doğrulaması için şifre
        // Şifre User Secrets veya ortam değişkenlerinden alınacaktır
        [Required]
        public string Password { get; set; } = string.Empty;

        // Gönderilen e-postalarda görünecek kurum adı
        [Required]
        public string SenderName { get; set; } = string.Empty;

        // Gönderilen e-postalarda kullanılacak kurum e-posta adresi
        [Required]
        [EmailAddress]
        public string SenderEmail { get; set; } = string.Empty;
    }
}
