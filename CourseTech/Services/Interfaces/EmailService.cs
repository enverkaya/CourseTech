
using CourseTech.Services.Interfaces;
using CourseTech.Settings;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Mail;

namespace CourseTech.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _settings;
        private readonly ILogger<EmailService> _logger;

        // SMTP ayarlarını ve log servisini sınıfa aktarır
        public EmailService(
            IOptions<SmtpSettings> options,
            ILogger<EmailService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        // Belirtilen alıcıya güvenli SMTP bağlantısıyla e-posta gönderir
        public async Task SendEmailAsync(
            string recipientEmail,
            string subject,
            string message,
            CancellationToken cancellationToken = default)
        {
            // Alıcı e-posta adresinin boş olmasını engeller
            if (string.IsNullOrWhiteSpace(recipientEmail))
            {
                throw new ArgumentException("Alıcı e-posta adresi boş olamaz.");
            }

            // E-posta konusunun boş olmasını engeller
            if (string.IsNullOrWhiteSpace(subject))
            {
                throw new ArgumentException("E-posta konusu boş olamaz.");
            }

            // Gönderilecek cevap metninin boş olmasını engeller
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("E-posta içeriği boş olamaz.");
            }

            // Alıcı e-posta adresini doğrular
            if (!MailboxAddress.TryParse(recipientEmail, out var recipient))
            {
                throw new ArgumentException("Geçersiz alıcı e-posta adresi.");
            }

            // Gönderici e-posta adresini SMTP ayarlarından alır
            var sender = new MailboxAddress(
                _settings.SenderName,
                _settings.SenderEmail);

            // E-posta içeriğini oluşturur
            var email = new MimeMessage();

            // Gönderici ve alıcı bilgilerini ekler
            email.From.Add(sender);
            email.To.Add(recipient);

            // E-posta konusunu belirler
            email.Subject = subject;

            // HTML çalıştırmadan düz metin e-posta oluşturur
            email.Body = new TextPart("plain")
            {
                Text = message
            };

            // Her gönderim için bağımsız SMTP bağlantısı oluşturur
            using var client = new MailKit.Net.Smtp.SmtpClient();

            // SMTP işlemlerinin en fazla 15 saniye sürmesini hedefler
            client.Timeout = 15000;

            try
            {
                // SMTP sunucusuna şifreli bağlantı kurar
                await client.ConnectAsync(
                    _settings.Host,
                    _settings.Port,
                    _settings.UseStartTls
                        ? SecureSocketOptions.StartTls
                        : SecureSocketOptions.SslOnConnect,
                    cancellationToken);

                // SMTP sunucusunda kullanıcı adı ve şifreyle doğrulama yapar
                await client.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password,
                    cancellationToken);

                // Hazırlanan e-postayı SMTP sunucusuna gönderir
                await client.SendAsync((MimeKit.MimeMessage)email, cancellationToken);

                // Gönderim tamamlandıktan sonra bağlantıyı düzgün kapatır
                await client.DisconnectAsync(true, cancellationToken);

                // Başarılı SMTP gönderimini içerik ve adres kaydetmeden loglar
                _logger.LogInformation("SMTP sunucusu e-postayı kabul etti.");
            }
            catch (Exception ex)
            {
                // E-posta içeriğini veya SMTP şifresini loglamadan hata türünü kaydeder
                _logger.LogWarning(
                    "E-posta gönderimi tamamlanamadı. Hata türü: {ErrorType}",
                    ex.GetType().Name);

                // Gönderim sonucu belirsiz olabileceği için hatayı üst katmana aktarır
                throw;
            }
        }
    }
}
