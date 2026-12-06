using System.Net;
using System.Net.Http.Json;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Abstract;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmirCoaching.Business.Services.Concrete;

// Brevo kişi API'si (POST /v3/contacts, DELETE /v3/contacts/{email}). API anahtarında Contacts yetkisi gerekir.
// E-posta adresi loga yazılmaz.
public class BrevoNewsletterListClient(HttpClient httpClient, IOptions<BrevoOptions> options, ILogger<BrevoNewsletterListClient> logger)
    : INewsletterListClient
{
    private readonly BrevoOptions _options = options.Value;

    public async Task AddAsync(string email, CancellationToken cancellationToken)
    {
        if (!IsConfigured())
            return;

        using var request = new HttpRequestMessage(HttpMethod.Post, "contacts")
        {
            Content = JsonContent.Create(new
            {
                email,
                listIds = new[] { _options.NewsletterListId },
                updateEnabled = true,     // kişi Brevo'da zaten varsa hata vermez, listeye eklenir
                emailBlacklisted = false  // daha önce çıkmış kişi sitede yeniden onay verdi
            })
        };
        await SendAsync(request, cancellationToken);
        logger.LogInformation("Bülten abonesi Brevo listesine eklendi");
    }

    public async Task RemoveAsync(string email, CancellationToken cancellationToken)
    {
        if (!IsConfigured())
            return;

        using var request = new HttpRequestMessage(HttpMethod.Delete,
            $"contacts/{Uri.EscapeDataString(email)}?identifierType=email_id");
        await SendAsync(request, cancellationToken, okWhenNotFound: true);
        logger.LogInformation("Bülten abonesi Brevo'dan silindi");
    }

    private bool IsConfigured()
    {
        if (!_options.IsNewsletterConfigured)
            logger.LogWarning("Bülten abonesi Brevo'ya iletilmedi: Brevo:ApiKey veya Brevo:NewsletterListId ayarlı değil");
        return _options.IsNewsletterConfigured;
    }

    private async Task SendAsync(HttpRequestMessage request, CancellationToken cancellationToken, bool okWhenNotFound = false)
    {
        request.Headers.Add("api-key", _options.ApiKey);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode || (okWhenNotFound && response.StatusCode == HttpStatusCode.NotFound))
            return;

        // Yalnızca hata kodu: Brevo'nun mesajı e-posta adresini içerebilir, loga gitmemeli
        var code = (await response.Content.ReadFromJsonAsync<BrevoError>(cancellationToken))?.Code;
        throw new HttpRequestException($"Brevo kişi isteği {(int)response.StatusCode} döndü: {code}", null, response.StatusCode);
    }

    private sealed record BrevoError(string? Code);
}
