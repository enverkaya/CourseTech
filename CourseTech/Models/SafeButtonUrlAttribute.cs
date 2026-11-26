using System.ComponentModel.DataAnnotations;

namespace CourseTech.Models
{
    public sealed class SafeButtonUrlAttribute : ValidationAttribute
    {
        public SafeButtonUrlAttribute()
            : base("Site içi bir bağlantı veya HTTP/HTTPS adresi giriniz.")
        {
        }

        public override bool IsValid(object? value) =>
            value == null || value is string url &&
            (string.IsNullOrWhiteSpace(url) || GetSafeUrl(url) != null);

        public static string? GetSafeUrl(string? value)
        {
            var url = value?.Trim();
            if (string.IsNullOrEmpty(url) || url.Any(char.IsControl) ||
                url.Contains('\\') || url.StartsWith("//", StringComparison.Ordinal))
            {
                return null;
            }

            // İlk yol parçasındaki iki nokta bir URL şeması belirtebilir.
            var firstSegment = url.Split('/', '?', '#')[0];
            if (!firstSegment.Contains(':'))
                return url;

            // Tarayıcıda çalıştırılabilir şemaları kabul etme.
            if ((!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
                 !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) ||
                !Uri.TryCreate(url, UriKind.Absolute, out var absoluteUrl) ||
                string.IsNullOrEmpty(absoluteUrl.Host))
            {
                return null;
            }

            return url;
        }
    }
}
