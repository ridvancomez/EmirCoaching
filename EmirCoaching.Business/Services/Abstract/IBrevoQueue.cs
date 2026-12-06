using EmirCoaching.Business.Common;

namespace EmirCoaching.Business.Services.Abstract;

// Brevo'ya gidecek işler (mail, bülten abonesi) sıraya alınır; API'deki BrevoWorker arka planda iletir.
// Böylece Brevo yavaşken veya hata verirken form isteği beklemez ve başarısız olmaz.
public interface IBrevoQueue
{
    // Sıra doluysa false döner (iş atlanır, kayıt yine de kaydedilmiştir)
    bool TryEnqueue(BrevoJob job);

    IAsyncEnumerable<BrevoJob> ReadAllAsync(CancellationToken cancellationToken);
}
