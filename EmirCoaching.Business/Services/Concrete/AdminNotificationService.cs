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
    // Paneldeki liste sayfaları (EmirCoaching.Admin/Pages/DietFormSubmissions.razor, ContactMessages.razor)
    public const string DietFormPanelPath = "/diet-form-submissions";
    public const string ContactMessagePanelPath = "/contact-messages";

    private const string PrivacyNote = "Kişisel ve sağlık bilgileri gizlilik gereği maile yazılmaz; ayrıntılar paneldedir.";

    // Türkiye 2016'dan beri sabit UTC+3 (yaz saati yok)
    private static readonly TimeSpan TurkeyOffset = TimeSpan.FromHours(3);

    // Yalnızca HTML'e özel karakterler kaçışlanır; Türkçe harfler olduğu gibi kalır
    private static readonly HtmlEncoder Html = HtmlEncoder.Create(UnicodeRanges.All);

    private readonly NotificationOptions _options = options.Value;

    public void DietFormSubmitted(DietFormSubmission submission, Package package) =>
        Notify("Diyet başvurusu", "Yeni diyet başvurusu", "Sitede yeni bir diyet başvurusu var.", "Başvuru no",
            submission.Id, submission.CreatedAt, package, DietFormPanelPath);

    public void ContactMessageReceived(ContactMessage message, Package? package) =>
        Notify("İletişim mesajı", "Yeni iletişim mesajı", "Siteden yeni bir iletişim mesajı geldi.", "Mesaj no",
            message.Id, message.CreatedAt, package, ContactMessagePanelPath);

    private void Notify(string logName, string title, string intro, string numberLabel,
        int id, DateTime createdAt, Package? package, string panelPath)
    {
        if (string.IsNullOrWhiteSpace(_options.Recipient))
        {
            logger.LogWarning("{Kind} {Id} bildirimi gönderilmedi: Notifications:Recipient ayarlı değil", logName, id);
            return;
        }

        var packageName = package is null ? null : $"{package.Name} ({package.Location})";
        var receivedAt = (createdAt == default ? DateTime.UtcNow : createdAt).Add(TurkeyOffset);
        var panelUrl = string.IsNullOrWhiteSpace(_options.AdminPanelUrl)
            ? null
            : _options.AdminPanelUrl.TrimEnd('/') + panelPath;

        var subject = $"{title} #{id}" + (packageName is null ? "" : $" – {packageName}");
        var lines = new List<string> { intro, $"{numberLabel}: {id}" };
        if (packageName is not null)
            lines.Add($"Paket: {packageName}");
        lines.Add($"Tarih: {receivedAt:dd.MM.yyyy HH:mm}");

        var text = string.Join("\n", lines)
                   + (panelUrl is null ? "" : $"\n\nPanelde aç: {panelUrl}")
                   + $"\n\n{PrivacyNote}";
        var html = string.Join("", lines.Select(l => $"<p>{Html.Encode(l)}</p>"))
                   + (panelUrl is null ? "" : $"<p><a href=\"{Html.Encode(panelUrl)}\">Panelde aç</a></p>")
                   + $"<p style=\"color:#666;font-size:12px\">{Html.Encode(PrivacyNote)}</p>";

        if (!emailQueue.TryEnqueue(new EmailMessage(_options.Recipient, subject, html, text)))
            logger.LogWarning("{Kind} {Id} bildirimi gönderilmedi: mail sırası dolu", logName, id);
    }
}
