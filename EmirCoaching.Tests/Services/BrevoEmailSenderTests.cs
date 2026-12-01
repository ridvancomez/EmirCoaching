using System.Net;
using System.Text.Json;
using AwesomeAssertions;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Concrete;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace EmirCoaching.Tests.Services;

public class BrevoEmailSenderTests
{
    private static readonly EmailMessage Message = new("koc@example.com", "Konu", "<p>Merhaba</p>", "Merhaba");

    private readonly FakeHandler _handler = new();

    [Fact]
    public async Task SendAsync_PostsMessageWithApiKey()
    {
        // Act
        await Sender(new BrevoOptions { ApiKey = "anahtar", SenderEmail = "bildirim@example.com", SenderName = "Emir" })
            .SendAsync(Message, CancellationToken.None);

        // Assert
        _handler.Request!.RequestUri.Should().Be(new Uri("https://api.brevo.com/v3/smtp/email"));
        _handler.Request.Headers.GetValues("api-key").Should().Equal("anahtar");
        var body = JsonDocument.Parse(_handler.Body!).RootElement;
        body.GetProperty("sender").GetProperty("email").GetString().Should().Be("bildirim@example.com");
        body.GetProperty("to")[0].GetProperty("email").GetString().Should().Be("koc@example.com");
        body.GetProperty("subject").GetString().Should().Be("Konu");
        body.GetProperty("htmlContent").GetString().Should().Be("<p>Merhaba</p>");
        body.GetProperty("textContent").GetString().Should().Be("Merhaba");
    }

    [Fact]
    public async Task SendAsync_WhenBrevoRejects_ThrowsWithReason()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("""{"code":"invalid_parameter","message":"sender is not valid"}""")
        };

        // Act
        var act = () => Sender(new BrevoOptions { ApiKey = "anahtar", SenderEmail = "x@example.com" })
            .SendAsync(Message, CancellationToken.None);

        // Assert — EmailWorker yeniden dener, sonunda sebebiyle loglar
        (await act.Should().ThrowAsync<HttpRequestException>()).WithMessage("*400*sender is not valid*");
    }

    [Fact]
    public async Task SendAsync_WithoutApiKey_SkipsWithoutCallingBrevo()
    {
        // Act — geliştirmede anahtarsız çalışılabilir
        await Sender(new BrevoOptions { SenderEmail = "x@example.com" }).SendAsync(Message, CancellationToken.None);

        // Assert
        _handler.Request.Should().BeNull();
    }

    private BrevoEmailSender Sender(BrevoOptions options) =>
        new(new HttpClient(_handler) { BaseAddress = new Uri(BrevoEmailSender.BaseAddress) },
            Options.Create(options), NullLogger<BrevoEmailSender>.Instance);

    private sealed class FakeHandler : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? Body { get; private set; }
        public HttpResponseMessage Response { get; set; } = new(HttpStatusCode.Created);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            return Response;
        }
    }
}
