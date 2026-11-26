using System.Globalization;
using CourseTech.Models.Payment;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CourseTech.Services
{
    public class PdfService : IPdfService
    {
        // İki nüshalı tahsilat makbuzu PDF dosyası oluşturur.
        public byte[] GenerateReceipt(PaymentDetailsViewModel model)
        {
            // İptal edilmiş tahsilatlar için makbuz oluşturulamaz.
            if (model.IsCancelled)
                throw new InvalidOperationException(
                    "İptal edilmiş tahsilat için makbuz oluşturulamaz.");

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(12, Unit.Millimetre);

                    page.DefaultTextStyle(style =>
                        style.FontFamily("Lato").FontSize(11));

                    page.Content().Column(column =>
                    {
                        // Kurum nüshası.
                        column.Item()
                            .Height(132, Unit.Millimetre)
                            .Element(container =>
                                ComposeReceipt(
                                    container,
                                    model,
                                    "KURUM NÜSHASI"));

                        // İki makbuz arasındaki kesme çizgisi.
                        column.Item()
                            .PaddingVertical(3)
                            .LineHorizontal(1)
                            .LineColor(Colors.Grey.Medium);

                        // Öğrenci nüshası.
                        column.Item()
                            .Height(132, Unit.Millimetre)
                            .Element(container =>
                                ComposeReceipt(
                                    container,
                                    model,
                                    "ÖĞRENCİ NÜSHASI"));
                    });
                });
            }).GeneratePdf();
        }

        // Tek bir makbuz nüshasının tasarımını oluşturur.
        private void ComposeReceipt(
            IContainer container,
            PaymentDetailsViewModel model,
            string copyType)
        {
            var culture = new CultureInfo("tr-TR");

            container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(14)
                .Column(column =>
                {
                    column.Spacing(7);

                    // Kurum adı.
                    column.Item()
                        .AlignCenter()
                        .Text("COURSETECH")
                        .FontSize(20)
                        .Bold();

                    // Makbuz başlığı.
                    column.Item()
                        .AlignCenter()
                        .Text("TAHSİLAT MAKBUZU")
                        .FontSize(14)
                        .SemiBold();

                    // Makbuz nüshasının türü.
                    column.Item()
                        .AlignCenter()
                        .Text(copyType)
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);

                    column.Item()
                        .PaddingVertical(3)
                        .LineHorizontal(1)
                        .LineColor(Colors.Grey.Lighten2);

                    // Makbuz numarası.
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Makbuz No:")
                            .SemiBold();

                        row.RelativeItem(2)
                            .Text(model.Id.ToString());
                    });

                    // Tahsilat sırasında saklanan öğrenci bilgisi.
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Öğrenci Adı Soyadı:")
                            .SemiBold();

                        // Uzun adlar imza alanını sonraki sayfaya taşırmasın.
                        row.RelativeItem(2)
                            .MaxHeight(30)
                            .ScaleToFit()
                            .Text(model.StudentFullName);
                    });

                    // Tahsilatın ait olduğu eğitim dönemi.
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Eğitim Dönemi:")
                            .SemiBold();

                        // Uzun dönem adlarında yalnızca bu metin kutusu ölçeklenir.
                        row.RelativeItem(2)
                            .MaxHeight(30)
                            .ScaleToFit()
                            .Text(model.AcademicPeriodName);
                    });
                   

                    // Tahsilatın gerçekleştiği tarih.
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Ödeme Tarihi:")
                            .SemiBold();

                        row.RelativeItem(2)
                            .Text(model.PaymentDate.ToString(
                                "dd.MM.yyyy", culture));
                    });

                    // Tahsilat yöntemi.
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Ödeme Yöntemi:")
                            .SemiBold();

                        row.RelativeItem(2)
                            .Text(model.PaymentMethod);
                    });

                    // Taksit veya genel ödeme bilgisi.
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Ödeme Türü:")
                            .SemiBold();

                        row.RelativeItem(2)
                            .Text(model.InstallmentNumber.HasValue
                                ? $"{model.InstallmentNumber.Value}. Taksit"
                                : "Genel Ödeme");
                    });

                    // Tahsil edilen tutar.
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Ödenen Tutar:")
                            .SemiBold();

                        row.RelativeItem(2)
                            .Text(
                                model.Amount.ToString("N0", culture) +
                                " TL")
                            .Bold()
                            .FontSize(14);
                    });

                    // Kurum yetkilisinin imza alanı.
                    column.Item()
                        .PaddingTop(8)
                        .AlignRight()
                        .Text("Kurum Yetkilisi İmza:");

                    column.Item()
                        .PaddingTop(20)
                        .AlignRight()
                        .Text("........................................");
                });
        }
    }
}
