using EmirCoaching.Business.Dtos;
using EmirCoaching.Entities.Common;
using EmirCoaching.Entities.Entities;

namespace EmirCoaching.Business.Mapping;

// Yasal metinler ve site formları (iletişim, diyet başvurusu, bülten)
public sealed partial class DtoMapper
{
    public LegalDocumentResponse ToResponse(LegalDocument document) => new()
    {
        Id = document.Id,
        Type = document.Type,
        Title = document.Title,
        Version = document.Version,
        Note = document.Note,
        FileUrl = Url(document.FilePath),
        ContentHtml = document.ContentHtml,
        PublishedAt = document.PublishedAt
    };

    public LegalDocumentRevisionResponse ToResponse(LegalDocumentRevision revision) => new()
    {
        Version = revision.Version,
        Note = revision.Note,
        RevisedAt = revision.RevisedAt
    };

    // Onay (PrivacyAccepted) entity'ye değil ConsentRecord'a yazılır
    public ContactMessage ToEntity(CreateContactMessageRequest request) => new()
    {
        Name = request.Name,
        Phone = request.Phone,
        Email = request.Email,
        PackageId = request.PackageId,
        Location = ParseLocation(request.Location),
        Message = request.Message
    };

    public ContactMessageResponse ToResponse(ContactMessage message) => new()
    {
        Id = message.Id,
        Name = message.Name,
        Phone = message.Phone,
        Email = message.Email,
        Location = message.Location,
        Message = message.Message,
        Status = message.Status,
        PackageId = message.PackageId,
        PackageName = message.Package?.Name,
        CreatedAt = message.CreatedAt
    };

    // Onaylar (PrivacyAccepted, HealthDataConsent) entity'ye değil ConsentRecord'a yazılır
    public DietFormSubmission ToEntity(CreateDietFormSubmissionRequest request) => new()
    {
        PackageId = request.PackageId,
        FullName = request.FullName,
        Gender = request.Gender,
        Age = request.Age,
        Email = request.Email,
        PhoneNumber = request.PhoneNumber,
        HeightCm = request.HeightCm,
        CurrentWeight = request.CurrentWeight,
        TargetWeight = request.TargetWeight
    };

    public DietFormSubmissionResponse ToResponse(DietFormSubmission submission) => new()
    {
        Id = submission.Id,
        PackageId = submission.PackageId,
        PackageName = submission.Package?.Name ?? string.Empty,
        PackageLocation = submission.Package?.Location ?? default,
        PackageIsDeleted = submission.Package?.IsDeleted ?? false,
        FullName = submission.FullName,
        Gender = submission.Gender,
        Age = submission.Age,
        Email = submission.Email,
        PhoneNumber = submission.PhoneNumber,
        HeightCm = submission.HeightCm,
        CurrentWeight = submission.CurrentWeight,
        TargetWeight = submission.TargetWeight,
        ClientFormUrl = submission.ClientFormUrl,
        Status = submission.Status,
        CreatedAt = submission.CreatedAt
    };

    public NewsletterSubscriberResponse ToResponse(NewsletterSubscriber subscriber) => new()
    {
        Id = subscriber.Id,
        Email = subscriber.Email,
        IsActive = subscriber.IsActive,
        CreatedAt = subscriber.CreatedAt
    };

    // Front-end "evde" / "salonda" değerleri (validator geçersiz değeri önceden reddeder)
    private static PackageLocation? ParseLocation(string? value) => value switch
    {
        "evde" => PackageLocation.Evde,
        "salonda" => PackageLocation.Salonda,
        _ => null
    };
}
