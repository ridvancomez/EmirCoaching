using EmirCoaching.Business.Dtos;
using EmirCoaching.Entities.Entities;
using EmirCoaching.Entities.Identity;

namespace EmirCoaching.Business.Mapping;

public sealed partial class DtoMapper
{
    public BlogPostResponse ToResponse(BlogPost post) => BlogPostBase<BlogPostResponse>(post);

    // RelatedPosts servis tarafından ayrıca doldurulur
    public BlogPostDetailResponse ToDetailResponse(BlogPost post) => BlogPostBase<BlogPostDetailResponse>(post) with
    {
        ContentHtml = post.ContentHtml,
        CoverImageCaption = post.CoverImageCaption,
        MetaTitle = post.MetaTitle,
        MetaDescription = post.MetaDescription,
        Tags = post.Tags.Select(t => t.BlogTag.Name).ToList(),
        Author = post.Author is null ? null : ToBlogAuthorResponse(post.Author),
        RecommendedPackage = post.RecommendedPackage is null ? null : ToResponse(post.RecommendedPackage),
        AuthorId = post.AuthorId,
        RecommendedPackageId = post.RecommendedPackageId
    };

    // Unvan yalnızca koçun yazılarında görünür ("Baş Antrenör"); diğer yazarlarda satır hiç gösterilmez
    public BlogAuthorResponse ToBlogAuthorResponse(AppUser user) => new()
    {
        FullName = user.FullName,
        Title = user.IsCoach ? user.Title : null,
        Bio = user.Bio,
        AvatarUrl = Url(user.AvatarPath)
    };

    // Etiketler BlogPostService.SetTagsAsync'te kurulur; yayın durumu publish/unpublish uçlarıyla değişir
    public BlogPost ToEntity(CreateBlogPostRequest request) => Apply(request, new BlogPost());

    public BlogPost Apply(CreateBlogPostRequest request, BlogPost post)
    {
        post.Title = request.Title;
        post.Slug = request.Slug;
        post.Summary = request.Summary;
        post.ContentHtml = request.ContentHtml;
        post.CoverImagePath = request.CoverImagePath;
        post.CoverImageCaption = request.CoverImageCaption;
        post.ReadingMinutes = request.ReadingMinutes;
        post.IsFeatured = request.IsFeatured;
        post.CategoryId = request.CategoryId;
        post.AuthorId = request.AuthorId;
        post.RecommendedPackageId = request.RecommendedPackageId;
        post.MetaTitle = request.MetaTitle;
        post.MetaDescription = request.MetaDescription;
        return post;
    }

    public BlogCategoryResponse ToResponse(BlogCategory category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Slug = category.Slug
    };

    public BlogCategory Apply(CreateBlogCategoryRequest request, BlogCategory category)
    {
        category.Name = request.Name;
        category.Slug = request.Slug;
        return category;
    }

    // BlogPostResponse ve BlogPostDetailResponse'un ortak alanları
    private T BlogPostBase<T>(BlogPost post) where T : BlogPostResponse, new() => new()
    {
        Id = post.Id,
        Title = post.Title,
        Slug = post.Slug,
        Summary = post.Summary,
        CoverImageUrl = Url(post.CoverImagePath),
        ReadingMinutes = post.ReadingMinutes,
        PublishedAt = post.PublishedAt,
        IsFeatured = post.IsFeatured,
        CategoryName = post.Category?.Name ?? string.Empty,
        CategorySlug = post.Category?.Slug ?? string.Empty,
        CategoryId = post.CategoryId,
        IsPublished = post.IsPublished
    };
}
