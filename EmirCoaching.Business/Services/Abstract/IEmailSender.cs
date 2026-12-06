using EmirCoaching.Business.Common;

namespace EmirCoaching.Business.Services.Abstract;

// Maili sağlayıcıya (Brevo) iletir. Gönderilemezse exception fırlatır; yeniden deneme BrevoWorker'dadır.
public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
