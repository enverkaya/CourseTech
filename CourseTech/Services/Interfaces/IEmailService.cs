
namespace CourseTech.Services.Interfaces
{
    public interface IEmailService
    {
        // Belirtilen alıcıya güvenli şekilde düz metin e-posta gönderir
        Task SendEmailAsync(
            string recipientEmail,
            string subject,
            string message,
            CancellationToken cancellationToken = default);
    }
}
