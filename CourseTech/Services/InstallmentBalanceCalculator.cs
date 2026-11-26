using CourseTech.Entities;

namespace CourseTech.Services
{
    internal static class InstallmentBalanceCalculator
    {
        // Taksitlerin kalan borçlarını, doğrudan ve genel ödemeleri
        // dikkate alarak hesaplar.
        internal static Dictionary<int, decimal> CalculateRemaining(
            StudentPaymentPlan plan)
        {
            // Ödeme planındaki taksitleri numaralarına göre sıralar.
            var installments = plan.Installments
                .OrderBy(i => i.InstallmentNumber)
                .ThenBy(i => i.Id)
                .ToList();

            // Her taksitin başlangıçtaki tutarını kalan borç olarak kaydeder.
            // Key: Taksit Id, Value: Kalan borç.
            var remaining = installments.ToDictionary(
                i => i.Id,
                i => i.Amount);

            // İptal edilmiş tahsilatları hesaplamaya dahil etmez.
            var activePayments = plan.Payments
                .Where(p => !p.IsCancelled)
                .ToList();

            // Önce belirli taksitlere yapılmış tahsilatları düşer.
            foreach (var payment in activePayments
                .Where(p => p.InstallmentId.HasValue))
            {
                var installmentId =
                    payment.InstallmentId!.Value;

                if (remaining.ContainsKey(installmentId))
                {
                    // Kalan borcun negatif olmasını engeller.
                    remaining[installmentId] = Math.Max(
                        0,
                        remaining[installmentId] - payment.Amount);
                }
            }

            // Belirli bir taksite bağlı olmayan genel ödemeleri toplar.
            var generalPaymentAmount = activePayments
                .Where(p => !p.InstallmentId.HasValue)
                .Sum(p => p.Amount);

            // Genel ödemeleri ilk açık taksitten başlayarak dağıtır.
            foreach (var installment in installments)
            {
                // Dağıtılacak genel ödeme kalmadıysa işlemi bitirir.
                if (generalPaymentAmount <= 0)
                {
                    break;
                }

                // Sıradaki taksitin mevcut kalan borcunu alır.
                var installmentRemaining =
                    remaining[installment.Id];

                // Taksitin kalan borcunu aşmayacak miktarda ödeme ayırır.
                var allocatedAmount = Math.Min(
                    installmentRemaining,
                    generalPaymentAmount);

                // Ayrılan tutarı taksitin kalan borcundan düşer.
                remaining[installment.Id] -= allocatedAmount;

                // Kullanılan tutarı genel ödeme bakiyesinden düşer.
                generalPaymentAmount -= allocatedAmount;
            }

            // Her taksitin hesaplanan son kalan borcunu döndürür.
            return remaining;
        }
    }
}
