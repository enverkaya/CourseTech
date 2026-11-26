
using System.ComponentModel.DataAnnotations;
using CourseTech.Data;
using CourseTech.Models.ContactMessage;
using CourseTech.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Controllers
{
    // Cevap gönderme formundan yalnızca gerekli alanları alır
    public class ContactMessageReplyInputModel
    {
        // Cevap verilecek mesajın kimlik numarası
        [Range(1, int.MaxValue, ErrorMessage = "Geçersiz mesaj.")]
        public int Id { get; set; }

        // Admin tarafından yazılan cevap metni
        [Required(ErrorMessage = "Cevap mesajı zorunludur.")]
        [StringLength(5000, ErrorMessage = "Cevap en fazla 5000 karakter olabilir.")]
        public string ReplyMessage { get; set; } = string.Empty;
    }

    // Gelen mesajlar modülüne yalnızca Admin erişebilir
    [Authorize(Roles = "Admin")]
    public class ContactMessageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<ContactMessageController> _logger;

        // Tek uygulama sürecinde e-posta gönderme hızını kontrol eder
        private static readonly object ReplyRateLimitLock = new();
        private static readonly Queue<DateTime> ReplyAttemptTimes = new();

        // Veritabanı, e-posta ve log servislerini Controller'a aktarır
        public ContactMessageController(
            ApplicationDbContext context,
            IEmailService emailService,
            ILogger<ContactMessageController> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        // Gelen mesajları en yeniden en eskiye doğru listeler
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Mesajları yalnızca görüntüleme amacıyla veritabanından getirir
            var messages = await _context.ContactMessages
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.Id)
                .Select(x => new ContactMessageViewModel
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Subject = x.Subject,
                    IsRead = x.IsRead,
                    CreatedDate = x.CreatedDate,
                    IsReplied = x.IsReplied,
                    RepliedDate = x.RepliedDate,
                    ReplyStatus = x.ReplyStatus
                })
                .ToListAsync();

            // Gelen mesajları Index sayfasına gönderir
            return View(messages);
        }

        // Seçilen mesajın tüm detaylarını görüntüler
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // Geçersiz mesaj kimliklerini reddeder
            if (id <= 0)
            {
                return NotFound();
            }

            // Mesajı veritabanından bulur ve ViewModel'e dönüştürür
            var message = await _context.ContactMessages
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new ContactMessageViewModel
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Subject = x.Subject,
                    Message = x.Message,
                    IsRead = x.IsRead,
                    CreatedDate = x.CreatedDate,
                    IsReplied = x.IsReplied,
                    ReplyMessage = x.ReplyMessage,
                    RepliedDate = x.RepliedDate,
                    ReplyStatus = x.ReplyStatus,
                    ReplyOperationId = x.ReplyOperationId,
                    ReplyStartedDate = x.ReplyStartedDate,
                    ReplyCompletedDate = x.ReplyCompletedDate
                })
                .FirstOrDefaultAsync();

            // Mesaj bulunamadıysa 404 hatası döndürür
            if (message == null)
            {
                return NotFound();
            }

            // Mesajın detaylarını Details sayfasına gönderir
            return View(message);
        }

        // Mesajı okundu olarak işaretler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            // Geçersiz mesaj kimliklerini reddeder
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                // Yalnızca henüz okunmamış olan mesajın durumunu günceller
                var affectedRows = await _context.ContactMessages
                    .Where(x => x.Id == id && !x.IsRead)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.IsRead, true));

                // Güncelleme yapılmadıysa mesajın mevcut olup olmadığını kontrol eder
                if (affectedRows == 0)
                {
                    // Mesaj zaten okunmuş olabileceği için ayrıca kontrol eder
                    var exists = await _context.ContactMessages
                        .AnyAsync(x => x.Id == id);

                    // Mesaj veritabanında bulunamadıysa 404 hatası döndürür
                    if (!exists)
                    {
                        return NotFound();
                    }
                }

                // Başarılı işlem mesajını admin paneline aktarır
                TempData["Success"] = "Mesaj okundu olarak işaretlendi.";

                // Mesajın detay sayfasına geri döner
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                // Oluşan hatayı mesaj kimliğiyle birlikte loglara kaydeder
                _logger.LogError(
                    ex,
                    "Mesaj okundu olarak işaretlenemedi. Mesaj ID: {MessageId}",
                    id);

                // Teknik hata ayrıntılarını göstermeden kullanıcıyı bilgilendirir
                TempData["Error"] = "Mesajın okunma durumu güncellenirken bir hata oluştu.";

                // Hata durumunda mesajın detay sayfasına geri döner
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // Mesajı okunmadı olarak işaretler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsUnread(int id)
        {
            // Geçersiz mesaj kimliklerini reddeder
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                // Yalnızca okunmuş olan mesajın durumunu okunmadı olarak değiştirir
                var affectedRows = await _context.ContactMessages
                    .Where(x => x.Id == id && x.IsRead)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.IsRead, false));

                // Güncelleme yapılmadıysa mesajın mevcut olup olmadığını kontrol eder
                if (affectedRows == 0)
                {
                    // Mesaj zaten okunmamış olabileceği için ayrıca kontrol eder
                    var exists = await _context.ContactMessages
                        .AnyAsync(x => x.Id == id);

                    // Mesaj veritabanında bulunamadıysa 404 hatası döndürür
                    if (!exists)
                    {
                        return NotFound();
                    }
                }

                // Başarılı işlem mesajını admin paneline aktarır
                TempData["Success"] = "Mesaj okunmadı olarak işaretlendi.";

                // Gelen mesajlar listesine geri döner
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Oluşan hatayı mesaj kimliğiyle birlikte loglara kaydeder
                _logger.LogError(
                    ex,
                    "Mesaj okunmadı olarak işaretlenemedi. Mesaj ID: {MessageId}",
                    id);

                // Teknik hata ayrıntılarını göstermeden kullanıcıyı bilgilendirir
                TempData["Error"] = "Mesajın okunma durumu güncellenirken bir hata oluştu.";

                // Hata durumunda gelen mesajlar listesine geri döner
                return RedirectToAction(nameof(Index));
            }
        }

        // Gelen mesaja yalnızca bir kez e-posta cevabı gönderir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendReply(
            ContactMessageReplyInputModel model)
        {
            // Geçersiz mesaj kimliklerini reddeder
            if (model.Id <= 0)
            {
                return NotFound();
            }

            // Cevap metninin başındaki ve sonundaki boşlukları temizler
            model.ReplyMessage = model.ReplyMessage?.Trim()
                ?? string.Empty;

            // Boşluk temizlendikten sonra cevap metnini yeniden kontrol eder
            if (string.IsNullOrWhiteSpace(model.ReplyMessage) ||
                model.ReplyMessage.Length > 5000)
            {
                TempData["Error"] =
                    "Cevap mesajı zorunludur ve en fazla 5000 karakter olabilir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.Id });
            }

            // Formdan gelen diğer doğrulama hatalarını kontrol eder
            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Cevap bilgileri geçersiz. Lütfen kontrol edin.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.Id });
            }

            // Her gönderim için benzersiz işlem kimliği oluşturur
            var operationId = Guid.NewGuid();

            // Gönderim başlangıç tarihini UTC olarak belirler
            var startedDate = DateTime.UtcNow;

            // Veritabanından gönderim hakkı alınıp alınmadığını takip eder
            var sendingReserved = false;

            try
            {
                // Dakikalık gönderim sınırını kontrol eder
                if (!TryReserveReplyRateLimit())
                {
                    TempData["Error"] =
                        "Bir dakika içinde en fazla 3 cevap gönderilebilir. Lütfen bekleyin.";

                    return RedirectToAction(
                        nameof(Details),
                        new { id = model.Id });
                }

                // Cevap gönderilmemiş ve daha önce gönderim denenmemiş
                // mesaj için atomik olarak tek gönderim hakkı alır
                var affectedRows = await _context.ContactMessages
                    .Where(x =>
                        x.Id == model.Id &&
                        !x.IsReplied &&
                        x.ReplyStatus == "NotStarted" &&
                        x.ReplyOperationId == null)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.ReplyStatus, "Sending")
                        .SetProperty(x => x.ReplyOperationId, operationId)
                        .SetProperty(x => x.ReplyStartedDate, startedDate)
                        .SetProperty(x => x.ReplyCompletedDate, (DateTime?)null)
                        .SetProperty(x => x.ReplyMessage, model.ReplyMessage));

                // Başka bir istek gönderim hakkını aldıysa tekrar göndermez
                if (affectedRows == 0)
                {
                    // Mesajın veritabanında bulunup bulunmadığını kontrol eder
                    var exists = await _context.ContactMessages
                        .AnyAsync(x => x.Id == model.Id);

                    if (!exists)
                    {
                        return NotFound();
                    }

                    TempData["Error"] =
                        "Bu mesaj için cevap gönderimi daha önce başlatılmış veya tamamlanmış. Tekrar gönderim yapılamaz.";

                    return RedirectToAction(
                        nameof(Details),
                        new { id = model.Id });
                }

                // Gönderim hakkının başarıyla alındığını işaretler
                sendingReserved = true;

                // Alıcının e-posta adresini ve mesaj konusunu getirir
                var message = await _context.ContactMessages
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == model.Id &&
                        x.ReplyOperationId == operationId)
                    .Select(x => new
                    {
                        x.Email,
                        x.Subject
                    })
                    .FirstOrDefaultAsync();

                // Gönderim hakkı alındığı halde mesaj okunamıyorsa işlemi durdurur
                if (message == null)
                {
                    throw new InvalidOperationException(
                        "Gönderim için ayrılan mesaj bulunamadı.");
                }

                // Sabit bir e-posta konusu oluşturur
                // Ziyaretçinin girdiği konu SMTP başlığına eklenmez
                var emailSubject = "CourseTech - İletişim Mesajınıza Cevap";

                // E-posta metnini düz metin olarak hazırlar
                var emailBody =
                    "Merhaba,\n\n" +
                    model.ReplyMessage +
                    "\n\nSaygılarımızla,\nCourseTech";

                // Gmail SMTP servisi üzerinden ziyaretçiye cevap gönderir
                await _emailService.SendEmailAsync(
                    message.Email,
                    emailSubject,
                    emailBody);

                // SMTP sunucusu mesajı kabul ettikten sonra durumu günceller
                var completedDate = DateTime.UtcNow;

                // Yalnızca bu gönderim işlemine ait kaydı başarılı olarak işaretler
                var updatedRows = await _context.ContactMessages
                    .Where(x =>
                        x.Id == model.Id &&
                        x.ReplyOperationId == operationId &&
                        x.ReplyStatus == "Sending")
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.ReplyStatus, "Sent")
                        .SetProperty(x => x.IsReplied, true)
                        .SetProperty(x => x.IsRead, true)
                        .SetProperty(x => x.RepliedDate, completedDate)
                        .SetProperty(x => x.ReplyCompletedDate, completedDate));

                // Gönderim başarılı olsa bile kayıt güncellenmediyse
                // yanlış bir başarı mesajı göstermez
                if (updatedRows != 1)
                {
                    _logger.LogError(
                        "SMTP kabulü sonrası cevap durumu güncellenemedi. Mesaj ID: {MessageId}, İşlem ID: {OperationId}",
                        model.Id,
                        operationId);

                    TempData["Error"] =
                        "E-posta SMTP sunucusuna iletildi ancak kayıt durumu doğrulanamadı. Tekrar göndermeyin.";

                    return RedirectToAction(
                        nameof(Details),
                        new { id = model.Id });
                }

                // Başarılı işlemi mesaj içeriğini kaydetmeden loglar
                _logger.LogInformation(
                    "Mesaj cevabı SMTP sunucusu tarafından kabul edildi. Mesaj ID: {MessageId}, İşlem ID: {OperationId}",
                    model.Id,
                    operationId);

                // Admin panelinde başarılı gönderim bilgisini gösterir
                TempData["Success"] =
                    "Cevap e-posta sunucusuna başarıyla iletildi.";

                // Mesaj detaylarına geri döner
                return RedirectToAction(
                    nameof(Details),
                    new { id = model.Id });
            }
            catch (Exception ex)
            {
                // Hata türünü ve işlem kimliğini loglara kaydeder
                // E-posta içeriğini ve SMTP şifresini loglamaz
                _logger.LogError(
                    "Mesaj cevaplama işlemi tamamlanamadı. Mesaj ID: {MessageId}, İşlem ID: {OperationId}, Hata türü: {ErrorType}",
                    model.Id,
                    operationId,
                    ex.GetType().Name);

                // Gönderim hakkı alınmışsa sonuç belirsiz kabul edilir
                if (sendingReserved)
                {
                    try
                    {
                        // Yalnızca bu işleme ait devam eden kaydı Unknown yapar
                        await _context.ContactMessages
                            .Where(x =>
                                x.Id == model.Id &&
                                x.ReplyOperationId == operationId &&
                                x.ReplyStatus == "Sending")
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(x => x.ReplyStatus, "Unknown")
                                .SetProperty(
                                    x => x.ReplyCompletedDate,
                                    (DateTime?)DateTime.UtcNow));
                    }
                    catch (Exception updateException)
                    {
                        // Durum güncellemesi başarısız olursa ayrıca loglar
                        _logger.LogError(
                            "Belirsiz gönderim durumu kaydedilemedi. Mesaj ID: {MessageId}, Hata türü: {ErrorType}",
                            model.Id,
                            updateException.GetType().Name);
                    }

                    // Belirsiz gönderim sonucunda otomatik tekrar yapılmaz
                    TempData["Error"] =
                        "E-posta gönderiminin sonucu doğrulanamadı. Aynı cevabı tekrar göndermeyin; önce Gmail gönderilenler klasörünü kontrol edin.";
                }
                else
                {
                    // Gönderim hakkı alınmadan oluşan hatayı bildirir
                    TempData["Error"] =
                        "Cevap gönderme işlemi başlatılamadı.";
                }

                // Mesaj detay sayfasına geri döner
                return RedirectToAction(
                    nameof(Details),
                    new { id = model.Id });
            }
        }

        // Bir dakika içinde en fazla üç cevap gönderme denemesine izin verir
        private static bool TryReserveReplyRateLimit()
        {
            // Birden fazla isteğin aynı anda sınırı aşmasını engeller
            lock (ReplyRateLimitLock)
            {
                // Kontrol anını UTC olarak alır
                var now = DateTime.UtcNow;

                // Bir dakikadan eski gönderim denemelerini kuyruktan çıkarır
                while (ReplyAttemptTimes.Count > 0 &&
                       now - ReplyAttemptTimes.Peek() >=
                       TimeSpan.FromMinutes(1))
                {
                    ReplyAttemptTimes.Dequeue();
                }

                // Son bir dakika içinde üç deneme varsa isteği reddeder
                if (ReplyAttemptTimes.Count >= 3)
                {
                    return false;
                }

                // Yeni gönderim denemesini kaydeder
                ReplyAttemptTimes.Enqueue(now);

                // Gönderime devam edilmesine izin verir
                return true;
            }
        }
    }
}
