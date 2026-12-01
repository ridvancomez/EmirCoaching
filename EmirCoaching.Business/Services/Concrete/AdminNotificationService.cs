using System.Text.Encodings.Web;
using System.Text.Unicode;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Abstract;
using EmirCoaching.Entities.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmirCoaching.Business.Services.Concrete;

public class AdminNotificationService(
    IEmailQueue emailQueue,
    IOptions<NotificationOptions> options,
    ILogger<AdminNotificationService> logger) : IAdminNotificationService
{
    // Panelde başvuruların listelendiği sayfa (EmirCoaching.Admin/Pages/DietFormSubmissions.razor)
    public const string DietFormPanelPath = "/diet-form-submissions";

    // Türkiye 2016'dan beri sabit UTC+3 (yaz saati yok)
    private static readonly TimeSpan TurkeyOffset = TimeSpan.FromHours(3);

    // Yalnızca HTML'e özel karakterler kaçışlanır; Türkçe harfler olduğu gibi kalır
    private static readonly HtmlEncoder Html = HtmlEncoder.Create(UnicodeRanges.All);

    private readonly NotificationOptions _options = options.Value;

    public void DietFormSubmitted(DietFormSubmission submission, Package package)
    {
        if (string.IsNullOrWhiteSpace(_options.DietFormRecipient))
        {
            logger.LogWarning("Diyet formu {Id} bildirimi gönderilmedi: Notifications:DietFormRecipient ayarlı değil", submission.Id);
            return;
        }

        var packageName = $"{package.Name} ({package.Location})";
        var receivedAt = (submission.CreatedAt == default ? DateTime.UtcNow : submission.CreatedAt).Add(TurkeyOffset);
        var panelUrl = string.IsNullOrWhiteSpace(_options.AdminPanelUrl)
            ? null
            : _options.AdminPanelUrl.TrimEnd('/') + DietFormPanelPath;

        var subject = $"Yeni diyet başvurusu #{submission.Id} – {packageName}";
        var lines = new[]
        {
            "Sitede yeni bir diyet başvurusu var.",
            $"Başvuru no: {submission.Id}",
            $"Paket: {packageName}",
            $"Tarih: {receivedAt:dd.MM.yyyy HH:mm}"
        };
        const string privacyNote = "Kişisel ve sağlık bilgileri gizlilik gereği maile yazılmaz; ayrıntılar paneldedir.";

        var text = string.Join("\n", lines)
                   + (panelUrl is null ? "" : $"\n\nPanelde aç: {panelUrl}")
                   + $"\n\n{privacyNote}";
        var html = string.Join("", lines.Select(l => $"<p>{Html.Encode(l)}</p>"))
                   + (panelUrl is null ? "" : $"<p><a href=\"{Html.Encode(panelUrl)}\">Başvuruyu panelde aç</a></p>")
                   + $"<p style=\"color:#666;font-size:12px\">{Html.Encode(privacyNote)}</p>";

        if (!emailQueue.TryEnqueue(new EmailMessage(_options.DietFormRecipient, subject, html, text)))
            logger.LogWarning("Diyet formu {Id} bildirimi gönderilmedi: mail sırası dolu", submission.Id);
    }
}
