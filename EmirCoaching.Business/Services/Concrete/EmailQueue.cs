using System.Threading.Channels;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Abstract;

namespace EmirCoaching.Business.Services.Concrete;

// Bellekte sıra (singleton). Uygulama kapanırken sırada kalan mail kaybolur; başvurunun kendisi veritabanındadır.
public class EmailQueue : IEmailQueue
{
    private const int Capacity = 100;

    private readonly Channel<EmailMessage> _channel = Channel.CreateBounded<EmailMessage>(
        new BoundedChannelOptions(Capacity) { FullMode = BoundedChannelFullMode.Wait, SingleReader = true });

    public bool TryEnqueue(EmailMessage message) => _channel.Writer.TryWrite(message);

    public IAsyncEnumerable<EmailMessage> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
