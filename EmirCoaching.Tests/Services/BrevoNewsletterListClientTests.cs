using System.Net;
using System.Text.Json;
using AwesomeAssertions;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Concrete;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace EmirCoaching.Tests.Services;

public class BrevoNewsletterListClientTests
{
    private static readonly BrevoOptions Configured = new() { ApiKey = "anahtar", NewsletterListId = 7 };

    private readonly FakeHandler _handler = new();

    [Fact]
    public async Task AddAsync_PostsContactToNewsletterListAndReopensSubscription()
    {
        // Act
        await Client(Configured).AddAsync("ali@example.com", CancellationToken.None);

        // Assert
        _handler.Request!.Method.Should().Be(HttpMethod.Post);
        _handler.Request.RequestUri.Should().Be(new Uri("https://api.brevo.com/v3/contacts"));
        _handler.Request.Headers.GetValues("api-key").Should().Equal("anahtar");
        var body = JsonDocument.Parse(_handler.Body!).RootElement;
        body.GetProperty("email").GetString().Should().Be("ali@example.com");
        body.GetProperty("listIds")[0].GetInt32().Should().Be(7);
        body.GetProperty("updateEnabled").GetBoolean().Should().BeTrue();      // zaten kayıtlı kişi hata vermez
        body.GetProperty("emailBlacklisted").GetBoolean().Should().BeFalse();  // çıkmış kişi yeniden onay verdi
    }

    [Fact]
    public async Task RemoveAsync_DeletesContactByEscapedEmail()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.NoContent);

        // Act
        await Client(Configured).RemoveAsync("ali+bulten@example.com", CancellationToken.None);

        // Assert
        _handler.Request!.Method.Should().Be(HttpMethod.Delete);
        _handler.Request.RequestUri!.AbsoluteUri.Should()
            .Be("https://api.brevo.com/v3/contacts/ali%2Bbulten%40example.com?identifierType=email_id");
    }

    [Fact]
    public async Task RemoveAsync_WhenContactIsAlreadyGone_Succeeds()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.NotFound);

        // Act
        var act = () => Client(Configured).RemoveAsync("ali@example.com", CancellationToken.None);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task AddAsync_WhenBrevoRejects_ThrowsWithCodeButWithoutEmail()
    {
        // Arrange — Brevo'nun mesajı adresi içerebilir; loga yalnızca hata kodu gitmeli
        _handler.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("""{"code":"unauthorized","message":"ali@example.com is not allowed"}""",
                System.Text.Encoding.UTF8, "application/json")
        };

        // Act
        var act = () => Client(Configured).AddAsync("ali@example.com", CancellationToken.None);

        // Assert
        var exception = (await act.Should().ThrowAsync<HttpRequestException>()).Which;
        exception.Message.Should().Contain("401").And.Contain("unauthorized").And.NotContain("ali@example.com");
    }

    [Fact]
    public async Task AddAsync_WithoutListId_SkipsWithoutCallingBrevo()
    {
        // Act
        await Client(new BrevoOptions { ApiKey = "anahtar" }).AddAsync("ali@example.com", CancellationToken.None);

        // Assert
        _handler.Request.Should().BeNull();
    }

    private BrevoNewsletterListClient Client(BrevoOptions options) =>
        new(new HttpClient(_handler) { BaseAddress = new Uri(BrevoEmailSender.BaseAddress) },
            Options.Create(options), NullLogger<BrevoNewsletterListClient>.Instance);

    private sealed class FakeHandler : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? Body { get; private set; }
        public HttpResponseMessage Response { get; set; } = new(HttpStatusCode.Created);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return Response;
        }
    }
}
