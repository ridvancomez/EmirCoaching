using EmirCoaching.Business.Common;
using EmirCoaching.Business.Dtos;
using EmirCoaching.Entities.Entities;

namespace EmirCoaching.Business.Mapping;

// Site içeriği: SSS, sayaçlar, ayarlar, sosyal medya, sertifikalar, sayfa içerikleri, diyet programı, satın alma adımları
public sealed partial class DtoMapper
{
    public FaqResponse ToResponse(Faq faq) => new()
    {
        Id = faq.Id,
        Question = faq.Question,
        Answer = faq.Answer,
        Group = faq.Group,
        SortOrder = faq.SortOrder
    };

    public Faq Apply(CreateFaqRequest request, Faq faq)
    {
        faq.Question = request.Question;
        faq.Answer = request.Answer;
        faq.Group = request.Group;
        faq.SortOrder = request.SortOrder;
        return faq;
    }

    public SiteStatResponse ToResponse(SiteStat stat) => new()
    {
        Id = stat.Id,
        Label = stat.Label,
        Value = stat.Value,
        Suffix = stat.Suffix,
        SortOrder = stat.SortOrder
    };

    public SiteStat Apply(CreateSiteStatRequest request, SiteStat stat)
    {
        stat.Label = request.Label;
        stat.Value = request.Value;
        stat.Suffix = request.Suffix;
        stat.SortOrder = request.SortOrder;
        return stat;
    }

    public SiteSettingResponse ToResponse(SiteSetting setting) => new()
    {
        Phone = setting.Phone,
        Email = setting.Email,
        LegalEmail = setting.LegalEmail,
        Address = setting.Address,
        WorkingDays1 = setting.WorkingDays1,
        WorkingHours1 = setting.WorkingHours1,
        WorkingDays2 = setting.WorkingDays2,
        WorkingHours2 = setting.WorkingHours2
    };

    public SiteSetting Apply(UpdateSiteSettingRequest request, SiteSetting setting)
    {
        setting.Phone = request.Phone;
        setting.Email = request.Email;
        setting.LegalEmail = request.LegalEmail;
        setting.Address = request.Address;
        setting.WorkingDays1 = request.WorkingDays1;
        setting.WorkingHours1 = request.WorkingHours1;
        setting.WorkingDays2 = request.WorkingDays2;
        setting.WorkingHours2 = request.WorkingHours2;
        return setting;
    }

    public SocialLinkResponse ToResponse(SocialLink link) => new()
    {
        Id = link.Id,
        Platform = link.Platform,
        Url = link.Url,
        Description = link.Description,
        SortOrder = link.SortOrder,
        IsActive = link.IsActive
    };

    public SocialLink Apply(CreateSocialLinkRequest request, SocialLink link)
    {
        link.Platform = request.Platform;
        link.Url = request.Url;
        link.Description = request.Description;
        link.SortOrder = request.SortOrder;
        link.IsActive = request.IsActive;
        return link;
    }

    public SocialPostResponse ToResponse(SocialPost post) => new()
    {
        Id = post.Id,
        Platform = post.Platform,
        Title = post.Title,
        Caption = post.Caption,
        Hashtag = post.Hashtag,
        ImageUrl = RequiredUrl(post.ImagePath),
        Url = post.Url,
        LikeCount = post.LikeCount,
        PostedAt = post.PostedAt,
        SortOrder = post.SortOrder,
        IsActive = post.IsActive
    };

    // ExternalId ve LikeCount Instagram senkronundan gelir; panelden girilmez
    public SocialPost Apply(CreateSocialPostRequest request, SocialPost post)
    {
        post.Platform = request.Platform;
        post.Title = request.Title;
        post.Caption = request.Caption;
        post.Hashtag = request.Hashtag;
        post.ImagePath = request.ImagePath;
        post.Url = request.Url;
        post.PostedAt = request.PostedAt;
        post.SortOrder = request.SortOrder;
        post.IsActive = request.IsActive;
        return post;
    }

    public CertificateResponse ToResponse(Certificate certificate) => new()
    {
        Id = certificate.Id,
        Title = certificate.Title,
        Issuer = certificate.Issuer,
        IssuerFullName = certificate.IssuerFullName,
        Detail = certificate.Detail,
        Year = certificate.Year,
        LogoUrl = RequiredUrl(certificate.LogoPath),
        SortOrder = certificate.SortOrder,
        IsActive = certificate.IsActive
    };

    public Certificate Apply(CreateCertificateRequest request, Certificate certificate)
    {
        certificate.Title = request.Title;
        certificate.Issuer = request.Issuer;
        certificate.IssuerFullName = request.IssuerFullName;
        certificate.Detail = request.Detail;
        certificate.Year = request.Year;
        certificate.LogoPath = request.LogoPath;
        certificate.SortOrder = request.SortOrder;
        certificate.IsActive = request.IsActive;
        return certificate;
    }

    public PageContentResponse ToResponse(PageContent page) => new()
    {
        Id = page.Id,
        PageKey = page.PageKey,
        Title = page.Title,
        HighlightText = page.HighlightText,
        Description = page.Description,
        BackgroundImageUrl = Url(page.BackgroundImagePath),
        ButtonUrl = page.ButtonUrl
    };

    // Sayfa anahtarı sabittir (seed); yalnızca içerik güncellenir
    public PageContent Apply(UpdatePageContentRequest request, PageContent page)
    {
        page.Title = request.Title;
        page.HighlightText = request.HighlightText;
        page.Description = request.Description;
        page.BackgroundImagePath = request.BackgroundImagePath;
        page.ButtonUrl = request.ButtonUrl;
        return page;
    }

    public DietProgramResponse ToResponse(DietProgram program) => new()
    {
        Title = program.Title,
        DietitianTitle = program.DietitianTitle,
        DietitianFullName = program.DietitianFullName,
        DietitianPhotoUrl = Url(program.DietitianPhotoPath),
        IsActive = program.IsActive
    };

    public DietProgram Apply(UpdateDietProgramRequest request, DietProgram program)
    {
        program.Title = request.Title;
        program.DietitianTitle = request.DietitianTitle;
        program.DietitianFullName = request.DietitianFullName;
        program.DietitianPhotoPath = request.DietitianPhotoPath;
        program.IsActive = request.IsActive;
        return program;
    }

    public DietProgramStepResponse ToResponse(DietProgramStep step) => new()
    {
        Id = step.Id,
        Title = step.Title,
        Description = step.Description,
        Icon = step.Icon,
        IconName = DietProgramStepIcons.NameOf(step.Icon),
        SortOrder = step.SortOrder
    };

    public DietProgramStep Apply(CreateDietProgramStepRequest request, DietProgramStep step)
    {
        step.Title = request.Title;
        step.Description = request.Description;
        step.Icon = request.Icon;
        step.SortOrder = request.SortOrder;
        return step;
    }

    public PurchaseStepResponse ToResponse(PurchaseStep step) => new()
    {
        Id = step.Id,
        Title = step.Title,
        Description = step.Description,
        TimeLabel = step.TimeLabel,
        IconKey = step.IconKey,
        SortOrder = step.SortOrder
    };

    public PurchaseStep Apply(CreatePurchaseStepRequest request, PurchaseStep step)
    {
        step.Title = request.Title;
        step.Description = request.Description;
        step.TimeLabel = request.TimeLabel;
        step.IconKey = request.IconKey;
        step.SortOrder = request.SortOrder;
        return step;
    }
}
