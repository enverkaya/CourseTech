
using CourseTech.Models.Payment;

namespace CourseTech.Services
{
    public interface IPdfService
    {
        // Tahsilat makbuzunu PDF olarak oluşturur.
        byte[] GenerateReceipt(PaymentDetailsViewModel model);
    }
}
