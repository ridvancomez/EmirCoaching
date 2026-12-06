using EmirCoaching.Business.Common;
using EmirCoaching.Business.Services.Abstract;

namespace EmirCoaching.API.BackgroundJobs;

// IBrevoQueue'daki işleri (mail, bülten abonesi) sırayla Brevo'ya iletir. Hata uygulamayı ve formu etkilemez:
// birkaç kez yeniden denenir, yine olmazsa Error olarak loglanır ve iş atlanır (kayıt panelde zaten görünür).
public class BrevoWorker(IBrevoQueue queue, IServiceScopeFactory scopeFactory, ILogger<BrevoWorker> logger) : BackgroundService
{
    private static readonly TimeSpan[] RetryDelays = [TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1)];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var job in queue.ReadAllAsync(stoppingToken))
            {
                for (var attempt = 0; ; attempt++)
                {
                    try
                    {
                        await using var scope = scopeFactory.CreateAsyncScope();
                        await RunAsync(job, scope.ServiceProvider, stoppingToken);
                        break;
                    }
                    catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                    {
                        if (attempt >= RetryDelays.Length)
                        {
                            logger.LogError(ex, "Brevo işi başarısız oldu, atlandı: {Job}", job.Description);
                            break;
                        }

                        logger.LogWarning(ex, "Brevo işi başarısız oldu, yeniden denenecek: {Job}", job.Description);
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

    private static Task RunAsync(BrevoJob job, IServiceProvider services, CancellationToken cancellationToken) => job switch
    {
        EmailMessage message => services.GetRequiredService<IEmailSender>().SendAsync(message, cancellationToken),
        NewsletterContactJob { Remove: false } contact =>
            services.GetRequiredService<INewsletterListClient>().AddAsync(contact.Email, cancellationToken),
        NewsletterContactJob contact =>
            services.GetRequiredService<INewsletterListClient>().RemoveAsync(contact.Email, cancellationToken),
        _ => throw new InvalidOperationException($"Bilinmeyen Brevo işi: {job.GetType().Name}")
    };
}
