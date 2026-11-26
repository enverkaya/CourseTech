using Microsoft.AspNetCore.Http;

namespace CourseTech.Services
{
    public interface IImageService
    {
        // Görseli güvenli şekilde yükler ve kayıt yolunu döndürür.
        Task<string> UploadAsync(IFormFile file, string folderName);

        // Daha önce yüklenmiş görseli güvenli şekilde siler.
        Task DeleteAsync(string? imageUrl);
    }
}