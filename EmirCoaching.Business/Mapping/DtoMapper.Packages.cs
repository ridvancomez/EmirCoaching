using EmirCoaching.Business.Dtos;
using EmirCoaching.Entities.Entities;

namespace EmirCoaching.Business.Mapping;

public sealed partial class DtoMapper
{
    public PackageResponse ToResponse(Package package) => PackageBase<PackageResponse>(package);

    public PackageDetailResponse ToDetailResponse(Package package) => PackageBase<PackageDetailResponse>(package) with
    {
        MetaTitle = package.MetaTitle,
        MetaDescription = package.MetaDescription,
        Modules = package.Modules.Select(ToResponse).ToList(),
        Testimonials = package.Testimonials.Select(ToResponse).ToList(),
        TotalItemCount = package.Modules.Sum(m => m.Items.Count(i => !i.IsLocked))
    };

    public PackageHighlightResponse ToResponse(PackageHighlight highlight) => new()
    {
        Id = highlight.Id,
        Text = highlight.Text,
        SubText = highlight.SubText,
        IconKey = highlight.IconKey,
        IsLocked = highlight.IsLocked,
        SortOrder = highlight.SortOrder
    };

    public PackageModuleResponse ToResponse(PackageModule module) => new()
    {
        Id = module.Id,
        Title = module.Title,
        IconKey = module.IconKey,
        SortOrder = module.SortOrder,
        Items = module.Items.Select(ToResponse).ToList()
    };

    public PackageModuleItemResponse ToResponse(PackageModuleItem item) => new()
    {
        Id = item.Id,
        Text = item.Text,
        IsLocked = item.IsLocked,
        SortOrder = item.SortOrder
    };

    // Modüller ve öne çıkanlar PackageService.SyncChildren'da kurulur
    public Package ToEntity(CreatePackageRequest request) => Apply(request, new Package());

    public Package Apply(CreatePackageRequest request, Package package)
    {
        package.Name = request.Name;
        package.Slug = request.Slug;
        package.Subtitle = request.Subtitle;
        package.DurationMonths = request.DurationMonths;
        package.Price = request.Price;
        package.Location = request.Location;
        package.ShortDescription = request.ShortDescription;
        package.PurchaseUrl = request.PurchaseUrl;
        package.IsFeatured = request.IsFeatured;
        package.SortOrder = request.SortOrder;
        package.IsActive = request.IsActive;
        package.MetaTitle = request.MetaTitle;
        package.MetaDescription = request.MetaDescription;
        return package;
    }

    public TestimonialResponse ToResponse(Testimonial testimonial) => new()
    {
        Id = testimonial.Id,
        Name = testimonial.Name,
        Text = testimonial.Text,
        Rating = testimonial.Rating,
        SortOrder = testimonial.SortOrder,
        IsActive = testimonial.IsActive,
        ShowOnHome = testimonial.ShowOnHome,
        PackageId = testimonial.PackageId,
        PackageName = testimonial.Package?.Name ?? string.Empty,
        PackageDurationMonths = testimonial.Package?.DurationMonths ?? 0
    };

    public Testimonial ToEntity(CreateTestimonialRequest request) => Apply(request, new Testimonial());

    public Testimonial Apply(CreateTestimonialRequest request, Testimonial testimonial)
    {
        testimonial.Name = request.Name;
        testimonial.Text = request.Text;
        testimonial.Rating = request.Rating;
        testimonial.SortOrder = request.SortOrder;
        testimonial.IsActive = request.IsActive;
        testimonial.ShowOnHome = request.ShowOnHome;
        testimonial.PackageId = request.PackageId;
        return testimonial;
    }

    // PackageResponse ve PackageDetailResponse'un ortak alanları
    private T PackageBase<T>(Package package) where T : PackageResponse, new() => new()
    {
        Id = package.Id,
        Name = package.Name,
        Slug = package.Slug,
        Subtitle = package.Subtitle,
        DurationMonths = package.DurationMonths,
        Price = package.Price,
        MonthlyPrice = MonthlyPriceOf(package),
        Location = package.Location,
        ShortDescription = package.ShortDescription,
        PurchaseUrl = package.PurchaseUrl,
        IsFeatured = package.IsFeatured,
        SortOrder = package.SortOrder,
        IsActive = package.IsActive,
        Highlights = package.Highlights.Select(ToResponse).ToList()
    };

    // Kartta "ayda ≈ ₺2.667": tam sayıya yuvarlanır, .5 yukarı (15999 / 6 = 2666,5 → 2667)
    private static decimal MonthlyPriceOf(Package package) =>
        package.DurationMonths > 0
            ? Math.Round(package.Price / package.DurationMonths, MidpointRounding.AwayFromZero)
            : package.Price;
}
