using EmirCoaching.Business.Common;
using Microsoft.AspNetCore.Http;

namespace EmirCoaching.Business.Services.Abstract;

// Dosyalar wwwroot/uploads altına kaydedilir; dönen değer site köküne göre yoldur (/uploads/...).
// Geçersiz dosyada ArgumentException fırlatır.
public interface IFileStorageService
{
    // Kurallara uymayan dosya (boyut, tür, içerik imzası, klasör) Result.Invalid döner; başarıda kaydedilen yol
    Task<Result<string>> SaveImageAsync(IFormFile file, string? folder);
    Task DeleteAsync(string filePath);

    // Son değişikliği verilen tarihten eski tüm yüklemeler (/uploads/...); günlük temizlik için
    Task<IReadOnlyList<string>> ListAsync(DateTime modifiedBefore);
}
