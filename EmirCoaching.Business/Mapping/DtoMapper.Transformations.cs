using EmirCoaching.Business.Dtos;
using EmirCoaching.Entities.Entities;

namespace EmirCoaching.Business.Mapping;

public sealed partial class DtoMapper
{
    public TransformationResponse ToResponse(Transformation transformation) =>
        TransformationBase<TransformationResponse>(transformation);

    public TransformationDetailResponse ToDetailResponse(Transformation transformation) =>
        TransformationBase<TransformationDetailResponse>(transformation) with { Story = transformation.Story };

    public TransformationMetricResponse ToResponse(TransformationMetric metric) => new()
    {
        Id = metric.Id,
        Label = metric.Label,
        Value = metric.Value
    };

    // Ölçümler TransformationService.SyncMetrics'te kurulur
    public Transformation ToEntity(CreateTransformationRequest request) => Apply(request, new Transformation());

    public Transformation Apply(CreateTransformationRequest request, Transformation transformation)
    {
        transformation.ClientName = request.ClientName;
        transformation.Age = request.Age;
        transformation.DurationWeeks = request.DurationWeeks;
        transformation.TransformationTypeId = request.TransformationTypeId;
        transformation.Section = request.Section;
        transformation.Quote = request.Quote;
        transformation.Story = request.Story;
        transformation.BeforeImagePath = request.BeforeImagePath;
        transformation.AfterImagePath = request.AfterImagePath;
        transformation.BeforeSquarePath = request.BeforeSquarePath;
        transformation.AfterSquarePath = request.AfterSquarePath;
        transformation.Year = request.Year;
        transformation.AlignBottom = request.AlignBottom;
        transformation.ShowOnHome = request.ShowOnHome;
        transformation.SortOrder = request.SortOrder;
        transformation.IsActive = request.IsActive;
        return transformation;
    }

    public TransformationTypeResponse ToResponse(TransformationType type) => new()
    {
        Id = type.Id,
        Name = type.Name,
        Slug = type.Slug,
        SortOrder = type.SortOrder
    };

    public TransformationType Apply(CreateTransformationTypeRequest request, TransformationType type)
    {
        type.Name = request.Name;
        type.Slug = request.Slug;
        type.SortOrder = request.SortOrder;
        return type;
    }

    // TransformationResponse ve TransformationDetailResponse'un ortak alanları
    private T TransformationBase<T>(Transformation transformation) where T : TransformationResponse, new() => new()
    {
        Id = transformation.Id,
        ClientName = transformation.ClientName,
        Age = transformation.Age,
        DurationWeeks = transformation.DurationWeeks,
        TransformationTypeName = transformation.TransformationType?.Name ?? string.Empty,
        TransformationTypeSlug = transformation.TransformationType?.Slug ?? string.Empty,
        Section = transformation.Section,
        Quote = transformation.Quote,
        BeforeImageUrl = RequiredUrl(transformation.BeforeImagePath),
        AfterImageUrl = RequiredUrl(transformation.AfterImagePath),
        BeforeSquareUrl = Url(transformation.BeforeSquarePath),
        AfterSquareUrl = Url(transformation.AfterSquarePath),
        Year = transformation.Year,
        AlignBottom = transformation.AlignBottom,
        Metrics = transformation.Metrics.Select(ToResponse).ToList(),
        TransformationTypeId = transformation.TransformationTypeId,
        ShowOnHome = transformation.ShowOnHome,
        SortOrder = transformation.SortOrder,
        IsActive = transformation.IsActive
    };
}
