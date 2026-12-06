namespace EmirCoaching.Business.Common;

// appsettings "Brevo" bölümü. ApiKey yalnızca user-secrets / ortam değişkeninde durur.
// ApiKey veya SenderEmail boşsa mail gönderilmez, uyarı loglanır (geliştirmede anahtarsız çalışılabilsin diye)
public class BrevoOptions
{
    public const string SectionName = "Brevo";

    public string ApiKey { get; set; } = string.Empty;

    // Brevo'da doğrulanmış gönderen adresi (alan adı doğrulanana kadar kişisel bir adres olabilir)
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "Emir Coaching";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey) && !string.IsNullOrWhiteSpace(SenderEmail);
}

// appsettings "Notifications" bölümü: koça giden bildirimler
public class NotificationOptions
{
    public const string SectionName = "Notifications";

    // Yeni diyet başvurusu ve iletişim mesajı bildirimlerinin alıcısı; boşsa bildirim gönderilmez
    public string Recipient { get; set; } = string.Empty;

    // Admin panelinin adresi (ör. https://admin.emircoaching.com); boşsa mailde panel linki olmaz
    public string AdminPanelUrl { get; set; } = string.Empty;
}

public record EmailMessage(string To, string Subject, string HtmlContent, string TextContent);
