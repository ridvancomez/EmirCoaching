namespace EmirCoaching.Business.Common;

// appsettings "Brevo" bölümü. ApiKey yalnızca user-secrets / ortam değişkeninde durur.
// Eksik ayarda Brevo çağrılmaz, uyarı loglanır (geliştirmede anahtarsız çalışılabilsin diye)
public class BrevoOptions
{
    public const string SectionName = "Brevo";

    public string ApiKey { get; set; } = string.Empty;

    // Brevo'da doğrulanmış gönderen adresi (alan adı doğrulanana kadar kişisel bir adres olabilir)
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "Emir Coaching";

    // Bülten abonelerinin eklendiği Brevo kişi listesinin numarası (Contacts → Lists); 0 ise aboneler Brevo'ya gönderilmez
    public int NewsletterListId { get; set; }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey) && !string.IsNullOrWhiteSpace(SenderEmail);
    public bool IsNewsletterConfigured => !string.IsNullOrWhiteSpace(ApiKey) && NewsletterListId > 0;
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

// Brevo'ya arka planda iletilecek iş (IBrevoQueue). Description loga yazılır: kişisel veri içermez.
// İşin kendisi loglanmaz (record ToString e-posta adresini basar).
public abstract record BrevoJob
{
    public abstract string Description { get; }
}

public record EmailMessage(string To, string Subject, string HtmlContent, string TextContent) : BrevoJob
{
    public override string Description => $"mail gönderimi ({Subject})";
}

// Bülten abonesini Brevo'daki listeye ekler; Remove ise kişiyi Brevo'dan tamamen siler (KVKK silme talebi)
public record NewsletterContactJob(string Email, bool Remove) : BrevoJob
{
    public override string Description => Remove ? "bülten abonesini Brevo'dan silme" : "bülten abonesini Brevo listesine ekleme";
}
