using System.Net.Http.Json;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Abstract;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmirCoaching.Business.Services.Concrete;

// Brevo transactional mail API'si (POST /v3/smtp/email). HttpClient'ın BaseAddress'i API'de verilir.
public class BrevoEmailSender(HttpClient httpClient, IOptions<BrevoOptions> options, ILogger<BrevoEmailSender> logger)
    : IEmailSender
{
    public const string BaseAddress = "https://api.brevo.com/v3/";

    private readonly BrevoOptions _options = options.Value;

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        if (!_options.IsConfigured)
        {
            logger.LogWarning("Mail gönderilmedi: Brevo:ApiKey veya Brevo:SenderEmail ayarlı değil");
            return;
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "smtp/email")
        {
            Content = JsonContent.Create(new
            {
                sender = new { name = _options.SenderName, email = _options.SenderEmail },
                to = new[] { new { email = message.To } },
                subject = message.Subject,
                htmlContent = message.HtmlContent,
                textContent = message.TextContent
            })
        };
        request.Headers.Add("api-key", _options.ApiKey);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            // Brevo'nun hata gövdesi sebebi söyler (ör. gönderen doğrulanmamış); alıcı adresi içermez
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"Brevo mail isteği {(int)response.StatusCode} döndü: {body}",
                null, response.StatusCode);
        }

        logger.LogInformation("Mail gönderildi: {Subject}", message.Subject);
    }
}
