
using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Models.Faq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CourseTech.Controllers
{
    // FAQ bölümünü yalnızca Admin yönetebilir.
    [Authorize(Roles = "Admin")]
    public class FaqController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FaqController> _logger;

        // Veritabanı ve loglama servislerini alır.
        public FaqController(
            ApplicationDbContext context,
            ILogger<FaqController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // FAQ yönetim ekranını açar.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Sağdaki bilgi kutusunu getirir.
            var faqSection = await _context.FaqSections
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            // Soldaki soru-cevap kayıtlarını sırasıyla getirir.
            var questions = await _context.FrequentlyAskedQuestions
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Take(5)
                .ToListAsync();

            var model = new FaqViewModel();

            // Bilgi kutusu varsa alanları ViewModel'e aktarır.
            if (faqSection != null)
            {
                model.Id = faqSection.Id;
                model.Icon = faqSection.Icon;
                model.Title = faqSection.Title;
                model.Description = faqSection.Description;
                model.ButtonText = faqSection.ButtonText;
                model.ButtonUrl = faqSection.ButtonUrl;
            }

            // Yönetim ekranında her zaman beş soru alanı gösterir.
            for (int i = 0; i < 5; i++)
            {
                if (i < questions.Count)
                {
                    var question = questions[i];

                    model.Questions.Add(new FaqQuestionViewModel
                    {
                        Id = question.Id,
                        Question = question.Question,
                        Answer = question.Answer,
                        DisplayOrder = i + 1
                    });
                }
                else
                {
                    // Henüz kaydedilmemiş sorular için boş alan oluşturur.
                    model.Questions.Add(new FaqQuestionViewModel
                    {
                        DisplayOrder = i + 1
                    });
                }
            }

            return View(model);
        }

        // Bilgi kutusunu ve beş soruyu birlikte kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FaqViewModel model)
        {
            // Tam olarak beş soru gönderilmesini zorunlu tutar.
            if (model.Questions == null || model.Questions.Count != 5)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tam olarak 5 sıkça sorulan soru bulunmalıdır.");

                return View(model);
            }

            // Aynı soru kimliğinin tekrar gönderilmesini engeller.
            var submittedIds = model.Questions
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToList();

            if (submittedIds.Count != submittedIds.Distinct().Count())
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Aynı soru birden fazla gönderilemez.");
            }

            // Form alanlarının doğruluğunu kontrol eder.
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                // Bilgi kutusu ve sorular tek transaction ile kaydedilir.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                // Mevcut bilgi kutusunu veritabanından getirir.
                var faqSection = await _context.FaqSections
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync();

                // Bilgi kutusu yoksa yeni kayıt oluşturur.
                if (faqSection == null)
                {
                    faqSection = new FaqSection();
                    _context.FaqSections.Add(faqSection);
                }

                // Sağ taraftaki bilgi kutusunun alanlarını günceller.
                faqSection.Icon = model.Icon.Trim();
                faqSection.Title = model.Title.Trim();
                faqSection.Description = model.Description.Trim();
                faqSection.ButtonText = model.ButtonText.Trim();
                faqSection.ButtonUrl = model.ButtonUrl.Trim();

                // Veritabanındaki bütün soru kayıtlarını getirir.
                var existingQuestions =
                    await _context.FrequentlyAskedQuestions.ToListAsync();

                // Formdan gelen beş soruyu işler.
                for (int i = 0; i < model.Questions.Count; i++)
                {
                    var questionModel = model.Questions[i];

                    FrequentlyAskedQuestion question;

                    if (questionModel.Id > 0)
                    {
                        // Güncellenecek soruyu veritabanında bulur.
                        question = existingQuestions
                            .FirstOrDefault(x => x.Id == questionModel.Id)
                            ?? throw new InvalidOperationException(
                                "Güncellenecek soru bulunamadı.");
                    }
                    else
                    {
                        // Yeni soru kaydı oluşturur.
                        question = new FrequentlyAskedQuestion();
                        _context.FrequentlyAskedQuestions.Add(question);
                    }

                    // Soru ve cevap metinlerini günceller.
                    question.Question = questionModel.Question.Trim();
                    question.Answer = questionModel.Answer.Trim();

                    // Soruların sırasını formdaki konumuna göre belirler.
                    question.DisplayOrder = i + 1;
                }

                // Formda bulunmayan eski soruları temizler.
                var extraQuestions = existingQuestions
                    .Where(x => !submittedIds.Contains(x.Id))
                    .ToList();

                _context.FrequentlyAskedQuestions.RemoveRange(extraQuestions);

                // Bütün değişiklikleri veritabanına kaydeder.
                await _context.SaveChangesAsync();

                // Transaction işlemini tamamlar.
                await transaction.CommitAsync();

                TempData["Success"] =
                    "Sıkça sorulan sorular bölümü başarıyla kaydedildi.";

                // Formun tekrar gönderilmesini önler.
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                // Geçersiz soru kimliklerini loglar.
                _logger.LogWarning(
                    ex,
                    "FAQ bölümü güncelleme hatası.");

                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hataları loglar.
                _logger.LogError(
                    ex,
                    "FAQ bölümü kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    "FAQ bölümü kaydedilirken bir hata oluştu.");
            }

            return View(model);
        }
    }
}
