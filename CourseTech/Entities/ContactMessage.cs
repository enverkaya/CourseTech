
namespace CourseTech.Entities
{
    public class ContactMessage
    {
        // İletişim mesajının benzersiz kimlik numarası
        public int Id { get; set; }

        // Mesajı gönderen kişinin adı ve soyadı
        public string FullName { get; set; } = string.Empty;

        // Mesajı gönderen kişinin e-posta adresi
        public string Email { get; set; } = string.Empty;

        // Mesajı gönderen kişinin telefon numarası
        public string PhoneNumber { get; set; } = string.Empty;

        // Mesajın konusu
        public string Subject { get; set; } = string.Empty;

        // Mesajın içeriği
        public string Message { get; set; } = string.Empty;

        // Mesajın okunup okunmadığını belirtir
        public bool IsRead { get; set; } = false;

        // Mesajın gönderildiği tarih ve saat (UTC)
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Mesaja başarılı şekilde cevap gönderilip gönderilmediği
        public bool IsReplied { get; set; } = false;

        // Admin tarafından hazırlanan cevap metni
        public string? ReplyMessage { get; set; }

        // Cevabın başarıyla gönderildiği tarih ve saat (UTC)
        public DateTime? RepliedDate { get; set; }

        // E-posta gönderiminin mevcut durumu
        // NotStarted, Sending, Sent, Failed veya Unknown
        public string ReplyStatus { get; set; } = "NotStarted";

        // Her cevap gönderim denemesinin benzersiz kimliği
        public Guid? ReplyOperationId { get; set; }

        // Gönderim işleminin başlatıldığı tarih ve saat (UTC)
        public DateTime? ReplyStartedDate { get; set; }

        // Gönderim işleminin tamamlandığı tarih ve saat (UTC)
        public DateTime? ReplyCompletedDate { get; set; }
    }
}
