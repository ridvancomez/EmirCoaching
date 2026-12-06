using System.Threading.Channels;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Abstract;

namespace EmirCoaching.Business.Services.Concrete;

// Bellekte sıra (singleton). Uygulama kapanırken sırada kalan iş kaybolur; kaydın kendisi veritabanındadır.
public class BrevoQueue : IBrevoQueue
{
    private const int Capacity = 100;

    private readonly Channel<BrevoJob> _channel = Channel.CreateBounded<BrevoJob>(
        new BoundedChannelOptions(Capacity) { FullMode = BoundedChannelFullMode.Wait, SingleReader = true });

    public bool TryEnqueue(BrevoJob job) => _channel.Writer.TryWrite(job);

    public IAsyncEnumerable<BrevoJob> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
