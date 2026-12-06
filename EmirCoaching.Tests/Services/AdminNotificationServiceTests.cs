using AwesomeAssertions;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Abstract;
using EmirCoaching.Business.Services.Concrete;
using EmirCoaching.Entities.Common;
using EmirCoaching.Entities.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace EmirCoaching.Tests.Services;

public class AdminNotificationServiceTests
{
    private readonly Mock<IBrevoQueue> _queue = new();
    private EmailMessage? _sent;

    public AdminNotificationServiceTests() =>
        _queue.Setup(q => q.TryEnqueue(It.IsAny<BrevoJob>())).Callback<BrevoJob>(m => _sent = (EmailMessage)m).Returns(true);

    [Fact]
    public void DietFormSubmitted_QueuesMailWithNumberPackageAndPanelLink()
    {
        // Act
        Service("koc@example.com", "https://panel.test/").DietFormSubmitted(Submission(), Package());

        // Assert
        _sent!.To.Should().Be("koc@example.com");
        _sent.Subject.Should().Be("Yeni diyet başvurusu #12 – Dönüşüm <Protokolü> (Evde)");
        _sent.TextContent.Should().Contain("https://panel.test/diet-form-submissions").And.Contain("02.03.2026 13:30");
        _sent.HtmlContent.Should().Contain("Dönüşüm &lt;Protokolü&gt;"); // HTML'e kaçışlı yazılır
    }

    [Fact]
    public void DietFormSubmitted_DoesNotIncludePersonalOrHealthData()
    {
        // Act — mail yurt dışındaki sağlayıcıdan geçer; KVKK gereği yalnızca başvuru numarası gider
        Service("koc@example.com", "").DietFormSubmitted(Submission(), Package());

        // Assert
        foreach (var content in new[] { _sent!.Subject, _sent.TextContent, _sent.HtmlContent })
            content.Should().NotContainAny("Ayşe", "ayse@example.com", "05551112233", "172", "81", "64");
    }

    [Fact]
    public void DietFormSubmitted_WithoutRecipient_DoesNotQueue()
    {
        // Act
        Service("", "https://panel.test").DietFormSubmitted(Submission(), Package());

        // Assert
        _queue.Verify(q => q.TryEnqueue(It.IsAny<BrevoJob>()), Times.Never);
    }

    [Fact]
    public void ContactMessageReceived_QueuesMailWithoutSenderDetails()
    {
        // Act — paket seçilmemiş mesaj
        Service("koc@example.com", "https://panel.test").ContactMessageReceived(
            new ContactMessage { Id = 5, Name = "Mert Kaya", Phone = "05329998877", Email = "mert@example.com", Message = "Dizimde sakatlık var" },
            package: null);

        // Assert
        _sent!.Subject.Should().Be("Yeni iletişim mesajı #5");
        _sent.TextContent.Should().Contain("https://panel.test/contact-messages");
        foreach (var content in new[] { _sent.TextContent, _sent.HtmlContent })
            content.Should().NotContainAny("Mert", "05329998877", "mert@example.com", "sakatlık var");
    }

    private AdminNotificationService Service(string recipient, string panelUrl) => new(_queue.Object,
        Options.Create(new NotificationOptions { Recipient = recipient, AdminPanelUrl = panelUrl }),
        NullLogger<AdminNotificationService>.Instance);

    private static DietFormSubmission Submission() => new()
    {
        Id = 12,
        FullName = "Ayşe Yılmaz",
        Email = "ayse@example.com",
        PhoneNumber = "05551112233",
        HeightCm = 172,
        CurrentWeight = 81,
        TargetWeight = 64,
        CreatedAt = new DateTime(2026, 3, 2, 10, 30, 0, DateTimeKind.Utc)
    };

    private static Package Package() => new() { Id = 4, Name = "Dönüşüm <Protokolü>", Location = PackageLocation.Evde };
}
