
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace CourseTech.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;

        // İzin verilen maksimum görsel boyutu: 5 MB.
        private const long MaxFileSize = 5 * 1024 * 1024;

        // İzin verilen her uzantının MIME türü ve dosya imzası.
        private static readonly Dictionary<string, (string MimeType, byte[] Signature)> AllowedFormats = new()
        {
            [".jpg"] = ("image/jpeg", [0xFF, 0xD8, 0xFF]),
            [".jpeg"] = ("image/jpeg", [0xFF, 0xD8, 0xFF]),
            [".png"] = ("image/png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52]),
            [".gif"] = ("image/gif", [0x47, 0x49, 0x46, 0x38]),
            [".webp"] = ("image/webp", [0x52, 0x49, 0x46, 0x46])
        };

        // Servis için gerekli ortam bilgisini alır.
        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        // Görsel dosyasını güvenli şekilde yükler.
        public async Task<string> UploadAsync(
            IFormFile file,
            string folderName)
        {
            // Dosyanın boş olup olmadığını kontrol eder.
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("Yüklenecek görsel seçilmedi.");

            // Dosya boyutunu kontrol eder.
            if (file.Length > MaxFileSize)
                throw new InvalidOperationException("Görsel boyutu en fazla 5 MB olabilir.");

            // Klasör adının güvenli olup olmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(folderName) ||
                folderName.Length > 40 ||
                folderName.Any(c =>
                    !char.IsAsciiLetterOrDigit(c) &&
                    c != '-' &&
                    c != '_'))
            {
                throw new InvalidOperationException("Geçersiz klasör adı.");
            }

            // Dosyanın uzantısını alır.
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            // Uzantının izin verilen türlerden biri olup olmadığını kontrol eder.
            if (!AllowedFormats.TryGetValue(extension, out var format))
                throw new InvalidOperationException(
                    "Yalnızca JPG, JPEG, PNG, GIF ve WEBP dosyaları yüklenebilir.");

            // İzin verilen bir MIME türü tek başına yeterli değildir; uzantıyla eşleşmelidir.
            if (!string.Equals(file.ContentType, format.MimeType, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Görsel içerik türü dosya uzantısıyla uyuşmuyor.");

            // Dosyanın gerçek içeriğini kontrol eder.
            await using var stream = file.OpenReadStream();

            var headerLength = extension switch
            {
                ".gif" => 13,
                ".webp" => 20,
                _ => format.Signature.Length
            };
            var header = new byte[headerLength];

            var bytesRead = await stream.ReadAtLeastAsync(header, header.Length, false);

            if (bytesRead != header.Length || !header.AsSpan().StartsWith(format.Signature))
            {
                throw new InvalidOperationException(
                    "Dosya içeriği geçerli bir görsel değil.");
            }

            // GIF sürümü ve WebP'nin ilk parça türü, yalnızca önekten daha güçlü doğrulanır.
            if (extension == ".gif" && (header[4] is not ((byte)'7' or (byte)'9') || header[5] != (byte)'a'))
                throw new InvalidOperationException("Geçersiz GIF görseli.");

            if (extension == ".webp" &&
                (!header.AsSpan(8, 4).SequenceEqual("WEBP"u8) ||
                 !(header.AsSpan(12, 4).SequenceEqual("VP8 "u8) ||
                   header.AsSpan(12, 4).SequenceEqual("VP8L"u8) ||
                   header.AsSpan(12, 4).SequenceEqual("VP8X"u8))))
            {
                throw new InvalidOperationException("Geçersiz WEBP görseli.");
            }

            // Web kök dizininin mevcut olup olmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(_environment.WebRootPath))
                throw new InvalidOperationException(
                    "Web kök dizini bulunamadı.");

            // Dosyanın kaydedileceği klasörü belirler.
            var uploadFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                folderName);

            // Klasör mevcut değilse oluşturur.
            Directory.CreateDirectory(uploadFolder);

            // Kullanıcı dosya adını kullanmadan benzersiz ad oluşturur.
            var fileName = $"{Guid.NewGuid():N}{extension}";

            var filePath = Path.Combine(uploadFolder, fileName);

            // Dosyayı yeni bir dosya olarak kaydeder.
            await using (var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous))
            {
                stream.Position = 0;

                await stream.CopyToAsync(fileStream);
            }

            // Veritabanında saklanacak göreli yolu döndürür.
            return $"/uploads/{folderName}/{fileName}";
        }

        // Daha önce yüklenen görseli güvenli şekilde siler.
        public Task DeleteAsync(string? imageUrl)
        {
            // Boş görsel yolu varsa işlem yapmaz.
            if (string.IsNullOrWhiteSpace(imageUrl))
                return Task.CompletedTask;

            // Yalnızca uploads klasörü altındaki dosyalara izin verir.
            const string uploadPrefix = "/uploads/";

            if (!imageUrl.StartsWith(
                uploadPrefix,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Geçersiz görsel yolu.");
            }

            // URL içindeki dosya yolunu ayrıştırır.
            var relativePath = Uri.UnescapeDataString(
                imageUrl[uploadPrefix.Length..]);

            var segments = relativePath.Split('/');

            // Yalnızca klasör/dosya biçimindeki yolları kabul eder.
            if (segments.Length != 2 ||
                segments.Any(segment =>
                    string.IsNullOrWhiteSpace(segment) ||
                    segment == "." ||
                    segment == ".." ||
                    segment.IndexOfAny(
                        Path.GetInvalidFileNameChars()) >= 0))
            {
                throw new InvalidOperationException(
                    "Geçersiz dosya yolu.");
            }

            // Yalnızca bu servis tarafından oluşturulan dosya adlarını kabul eder.
            var extension = Path.GetExtension(segments[1]);

            if (!AllowedFormats.ContainsKey(extension) ||
                !Guid.TryParseExact(
                    Path.GetFileNameWithoutExtension(segments[1]),
                    "N",
                    out _))
            {
                throw new InvalidOperationException(
                    "Silinecek görsel yolu geçersiz.");
            }

            // Web kök dizinini kontrol eder.
            if (string.IsNullOrWhiteSpace(_environment.WebRootPath))
                throw new InvalidOperationException(
                    "Web kök dizini bulunamadı.");

            // Uploads ana klasörünün tam yolunu belirler.
            var uploadsRoot = Path.GetFullPath(
                Path.Combine(_environment.WebRootPath, "uploads"));

            // Silinecek dosyanın tam yolunu oluşturur.
            var filePath = Path.GetFullPath(
                Path.Combine(uploadsRoot, segments[0], segments[1]));

            // Dosyanın uploads klasörü dışına çıkmasını engeller.
            var allowedRoot = uploadsRoot.TrimEnd(
                Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;

            if (!filePath.StartsWith(
                allowedRoot,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Yetkisiz dosya erişimi.");
            }

            // Dosya mevcutsa siler.
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }
    }
}
