using FluentValidation;

namespace EmirCoaching.Business.Validation;

// Birden çok validator'da kullanılan ortak kurallar
public static class ValidationRules
{
    private const string SlugPattern = "^[a-z0-9]+(?:-[a-z0-9]+)*$";
    // Toplam 10–20 karakter (kolon 20), 10–15 rakam (E.164); yalnızca boşluk/tire/parantezden oluşan değer geçmez
    private const string PhonePattern = @"^(?=.{10,20}$)(?=(?:\D*\d){10,15}\D*$)\+?[0-9 ()-]+$";

    public static IRuleBuilderOptions<T, string> Slug<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(120)
            .Matches(SlugPattern).WithMessage("Slug yalnızca küçük harf, rakam ve tire (-) içerebilir.");

    public static IRuleBuilderOptions<T, string> Phone<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().Matches(PhonePattern).WithMessage("Geçerli bir telefon numarası girin.");

    public static IRuleBuilderOptions<T, string> HttpsUrl<T>(this IRuleBuilder<T, string> rule) =>
        rule.MaximumLength(300)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps)
            .WithMessage("Geçerli bir https adresi girin.");

    public static IRuleBuilderOptions<T, string> YouTubeUrl<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().HttpsUrl()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Host.EndsWith("youtube.com", StringComparison.OrdinalIgnoreCase) || uri.Host.Equals("youtu.be", StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Geçerli bir YouTube adresi girin.");

    // Google Form linki: docs.google.com/forms/... (yanıt linki dahil) veya forms.gle kısa linki
    public static IRuleBuilderOptions<T, string> GoogleFormUrl<T>(this IRuleBuilder<T, string> rule) =>
        rule.MaximumLength(500)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
                && ((uri.Host.Equals("docs.google.com", StringComparison.OrdinalIgnoreCase) && uri.AbsolutePath.StartsWith("/forms/"))
                    || uri.Host.Equals("forms.gle", StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Geçerli bir Google Form linki girin.");

    // 0–5 arası, 0.5'lik adımlarla (veritabanındaki CK_Testimonials_Rating ile aynı)
    public static IRuleBuilderOptions<T, decimal> Rating<T>(this IRuleBuilder<T, decimal> rule) =>
        rule.InclusiveBetween(0, 5).Must(r => r * 2 == decimal.Truncate(r * 2))
            .WithMessage("Puan 0 ile 5 arasında, yarım puanlık adımlarla olmalı.");

    // Sitenin kendi yolu: "//baska.site" (protokolsüz adres) ve ters bölü başka sunucuya gidebileceği için reddedilir
    public static IRuleBuilderOptions<T, string?> SitePath<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(300)
            .Must(p => p is null || IsSitePath(p))
            .WithMessage("Dosya yolu '/' ile başlamalı.");

    // Buton/bağlantı: site içi yol veya https adresi ("javascript:" gibi şemalar geçmez)
    public static IRuleBuilderOptions<T, string?> SiteLink<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(300)
            .Must(p => p is null || IsSitePath(p)
                || (Uri.TryCreate(p, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("Bağlantı '/' ile başlayan bir site yolu veya https adresi olmalı.");

    private static bool IsSitePath(string path) =>
        path.StartsWith('/') && !path.StartsWith("//") && !path.Contains('\\') && !path.Contains("..");
}
