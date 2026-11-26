
using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models.ContactMessage
{
    public class ContactMessageViewModel
    {
        // Mesajın benzersiz kimlik numarası
        public int Id { get; set; }

        // Mesajı gönderen kişinin adı ve soyadı
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        // Mesajı gönderen kişinin e-posta adresi
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        // Mesajı gönderen kişinin telefon numarası
        [Display(Name = "Telefon")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Mesajın konusu
        [Display(Name = "Konu")]
        public string Subject { get; set; } = string.Empty;

        // Mesajın içeriği
        [Display(Name = "Mesaj")]
        public string Message { get; set; } = string.Empty;

        // Mesajın admin tarafından okunup okunmadığı
        public bool IsRead { get; set; }

        // Mesajın gönderildiği tarih ve saat (UTC)
        [Display(Name = "Gönderilme Tarihi")]
        public DateTime CreatedDate { get; set; }

        // Mesaja başarılı şekilde cevap gönderilip gönderilmediği
        public bool IsReplied { get; set; }

        // Admin tarafından hazırlanan cevap metni
        [Display(Name = "Cevap Mesajı")]
        public string? ReplyMessage { get; set; }

        // Cevabın başarıyla gönderildiği tarih ve saat (UTC)
        [Display(Name = "Cevap Tarihi")]
        public DateTime? RepliedDate { get; set; }

        // E-posta gönderim durumu
        public string ReplyStatus { get; set; } = "NotStarted";

        // Cevap gönderim işleminin benzersiz kimliği
        public Guid? ReplyOperationId { get; set; }

        // E-posta gönderiminin başlatıldığı tarih ve saat (UTC)
        public DateTime? ReplyStartedDate { get; set; }

        // E-posta gönderiminin tamamlandığı tarih ve saat (UTC)
        public DateTime? ReplyCompletedDate { get; set; }
    }
}
