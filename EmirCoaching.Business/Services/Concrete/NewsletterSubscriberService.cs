using EmirCoaching.Business.Common;
using EmirCoaching.Business.Dtos;
using EmirCoaching.Business.Mapping;
using EmirCoaching.Business.Services.Abstract;
using EmirCoaching.Business.Validation;
using EmirCoaching.DataAccess.Repositories.UnitOfWork;
using EmirCoaching.Entities.Common;
using EmirCoaching.Entities.Entities;
using Microsoft.Extensions.Logging;

namespace EmirCoaching.Business.Services.Concrete;

public class NewsletterSubscriberService(
    IUnitOfWork unitOfWork,
    DtoMapper mapper,
    IConsentRecordService consentRecordService,
    IBrevoQueue brevoQueue,
    ILogger<NewsletterSubscriberService> logger) : INewsletterSubscriberService
{
    private const int MaxNewSubscriptionsPerIp = 3;
    private static readonly TimeSpan IpLimitWindow = TimeSpan.FromHours(24);
    private static readonly NewsletterEmailValidator EmailValidator = new();

    public async Task<Result> SubscribeAsync(SubscribeNewsletterRequest request, RequestInfo requestInfo)
    {
        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        var consents = request.Consents ?? [];

        var errors = await EmailValidator.GetErrorsAsync(email);
        if (!consents.TryGetValue(ConsentType.Gizlilik, out var privacyAccepted) || !privacyAccepted)
            errors.Add("Gizlilik Politikası onayı zorunludur.");
        // Bülten ticari elektronik iletidir: onay olmadan aktif abone oluşmaz
        if (!consents.TryGetValue(ConsentType.TicariIleti, out var commercialAccepted) || !commercialAccepted)
            errors.Add("Ticari elektronik ileti onayı zorunludur.");
        if (consents.Keys.Any(type => !Enum.IsDefined(type)))
            errors.Add("Geçersiz onay türü.");
        if (errors.Count > 0)
            return Result.Invalid(errors);

        var subscriber = await unitOfWork.NewsletterSubscribers.GetByEmailAsync(email);
        if (subscriber is null)
        {
            // Aynı IP'den 24 saatte en fazla 3 yeni abonelik (var olan e-postanın yenilenmesi sayılmaz)
            var since = DateTime.UtcNow - IpLimitWindow;
            if (await unitOfWork.NewsletterSubscribers.CountByIpSinceAsync(requestInfo.IpAddress, since) >= MaxNewSubscriptionsPerIp)
            {
                logger.LogWarning("Bülten aboneliği reddedildi: IP günlük sınırı aşıldı");
                return Result.TooManyRequests("Bu bağlantıdan bugün çok fazla abonelik yapıldı. Lütfen daha sonra tekrar deneyin.");
            }

            subscriber = new NewsletterSubscriber { Email = email, IsActive = true, IpAddress = requestInfo.IpAddress };
            await unitOfWork.NewsletterSubscribers.AddAsync(subscriber);
        }
        else
        {
            subscriber.IsActive = true;
        }

        // Her başvuruda onaylar yeniden kaydedilir (tarih + IP + metin sürümü)
        foreach (var (type, granted) in consents)
        {
            await consentRecordService.RecordAsync(new ConsentRecord
            {
                ConsentType = type,
                IsGranted = granted,
                IpAddress = requestInfo.IpAddress,
                UserAgent = requestInfo.UserAgent,
                NewsletterSubscriber = subscriber
            });
        }

        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("Bülten aboneliği {Id} kaydedildi", subscriber.Id);
        // Bülten ve hoş geldin maili Brevo'dan gider: abone oradaki listeye de eklenir (arka planda)
        SyncToBrevo(subscriber, remove: false);
        return Result.Success();
    }

    public async Task<Result<PagedResult<NewsletterSubscriberResponse>>> GetPagedAsync(int page, int size)
    {
        var subscribers = await unitOfWork.NewsletterSubscribers.GetPagedAsync(page, size);
        return Result<PagedResult<NewsletterSubscriberResponse>>.Success(
            DtoMapper.ToPaged(subscribers, mapper.ToResponse));
    }

    // KVKK silme talebi: kayıt onaylarıyla birlikte kalıcı silinir
    public async Task<Result> DeleteAsync(int id)
    {
        var subscriber = await unitOfWork.NewsletterSubscribers.GetByIdAsync(id);
        if (subscriber is null || !await unitOfWork.DeletePermanentlyAsync(unitOfWork.NewsletterSubscribers, id))
            return Result.NotFound("Abone bulunamadı.");

        logger.LogInformation("Bülten aboneliği {Id} kalıcı olarak silindi", id);
        SyncToBrevo(subscriber, remove: true);
        return Result.Success();
    }

    public async Task<Result> DeleteManyAsync(IReadOnlyCollection<int> ids)
    {
        const string notFound = "Seçilen abonelerden biri bulunamadı.";

        // Silinince e-posta adresi kalmaz; Brevo'dan da silebilmek için kayıtlar önce yüklenir
        var subscribers = await BulkDelete.LoadAsync(ids, unitOfWork.NewsletterSubscribers.GetByIdAsync, notFound);
        if (!subscribers.IsSuccess)
            return subscribers;

        if (!await unitOfWork.DeletePermanentlyAsync(unitOfWork.NewsletterSubscribers, ids))
            return Result.NotFound(notFound);

        logger.LogInformation("{Count} bülten aboneliği kalıcı olarak silindi: {Ids}", ids.Distinct().Count(), ids.Distinct());
        foreach (var subscriber in subscribers.Value!)
            SyncToBrevo(subscriber, remove: true);
        return Result.Success();
    }

    private void SyncToBrevo(NewsletterSubscriber subscriber, bool remove)
    {
        if (!brevoQueue.TryEnqueue(new NewsletterContactJob(subscriber.Email, remove)))
            logger.LogWarning("Bülten aboneliği {Id} Brevo'ya iletilemedi: sıra dolu", subscriber.Id);
    }
}
