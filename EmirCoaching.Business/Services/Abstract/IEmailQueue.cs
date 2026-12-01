using EmirCoaching.Business.Common;

namespace EmirCoaching.Business.Services.Abstract;

// Gönderilecek mailler sıraya alınır; API'deki EmailWorker arka planda gönderir.
// Böylece mail servisi yavaşken veya hata verirken form isteği beklemez ve başarısız olmaz.
public interface IEmailQueue
{
    // Sıra doluysa false döner (mail atlanır, kayıt yine de kaydedilmiştir)
    bool TryEnqueue(EmailMessage message);

    IAsyncEnumerable<EmailMessage> ReadAllAsync(CancellationToken cancellationToken);
}
