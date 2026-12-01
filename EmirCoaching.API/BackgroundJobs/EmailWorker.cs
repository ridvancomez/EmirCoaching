using EmirCoaching.Business.Services.Abstract;

namespace EmirCoaching.API.BackgroundJobs;

// IEmailQueue'daki mailleri sırayla gönderir. Hata uygulamayı ve formu etkilemez: birkaç kez yeniden denenir,
// yine olmazsa Error olarak loglanır ve mail atlanır (başvuru panelde zaten görünür).
public class EmailWorker(IEmailQueue queue, IServiceScopeFactory scopeFactory, ILogger<EmailWorker> logger) : BackgroundService
{
    private static readonly TimeSpan[] RetryDelays = [TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1)];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var message in queue.ReadAllAsync(stoppingToken))
            {
                for (var attempt = 0; ; attempt++)
                {
                    try
                    {
                        await using var scope = scopeFactory.CreateAsyncScope();
                        await scope.ServiceProvider.GetRequiredService<IEmailSender>().SendAsync(message, stoppingToken);
                        break;
                    }
                    catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                    {
                        if (attempt >= RetryDelays.Length)
                        {
                            logger.LogError(ex, "Mail gönderilemedi, atlandı: {Subject}", message.Subject);
                            break;
                        }

                        logger.LogWarning(ex, "Mail gönderilemedi, yeniden denenecek: {Subject}", message.Subject);
                        await Task.Delay(RetryDelays[attempt], stoppingToken);
                    }
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // uygulama kapanıyor
        }
    }
}
