using AwesomeAssertions;
using EmirCoaching.DataAccess.Repositories.Concrete;
using EmirCoaching.Entities.Common;
using EmirCoaching.Entities.Entities;
using EmirCoaching.Tests.Helpers;

namespace EmirCoaching.Tests.Repositories;

public class BlogPostRepositoryTests : IDisposable
{
    private readonly SqliteDatabase _db = new();

    public void Dispose() => _db.Dispose();

    // Seed'deki "beslenme" kategorisine (Id 1) yayında bir yazı; verilen paketi önerir
    private async Task<(BlogPost Post, Package Package)> AddPostRecommendingAsync(bool packageIsActive)
    {
        await using var context = _db.CreateContext();
        var package = new Package
        {
            Name = "Paket", Slug = "onerilen-paket", Subtitle = "Alt", DurationMonths = 6, Price = 1000,
            Location = PackageLocation.Salonda, ShortDescription = "Kısa", PurchaseUrl = "https://example.com",
            IsActive = packageIsActive
        };
        var post = new BlogPost
        {
            Title = "Yazı", Slug = "yazi", Summary = "Özet", ContentHtml = "<p>İçerik</p>", ReadingMinutes = 3,
            IsPublished = true, PublishedAt = DateTime.UtcNow.AddDays(-1), CategoryId = 1, RecommendedPackage = package
        };
        context.BlogPosts.Add(post);
        await context.SaveChangesAsync();
        return (post, package);
    }

    [Fact]
    public async Task GetBySlugAsync_WithInactiveRecommendedPackage_HidesRecommendation()
    {
        // Arrange — satıştan kaldırılan paket sitede önerilmez (detayı da 404)
        await AddPostRecommendingAsync(packageIsActive: false);

        // Act
        await using var context = _db.CreateContext();
        var post = await new BlogPostRepository(context).GetBySlugAsync("yazi");

        // Assert
        post!.RecommendedPackage.Should().BeNull();
    }

    [Fact]
    public async Task GetBySlugAsync_WithActiveRecommendedPackage_ReturnsIt()
    {
        // Arrange
        await AddPostRecommendingAsync(packageIsActive: true);

        // Act
        await using var context = _db.CreateContext();
        var post = await new BlogPostRepository(context).GetBySlugAsync("yazi");

        // Assert
        post!.RecommendedPackage!.Slug.Should().Be("onerilen-paket");
    }

    [Fact]
    public async Task ClearRecommendedPackageAsync_RemovesRecommendationOfDeletedPackage()
    {
        // Arrange
        var (post, package) = await AddPostRecommendingAsync(packageIsActive: true);

        // Act — PackageService silmeyle aynı kayıtta çağırır
        await using (var context = _db.CreateContext())
        {
            await new BlogPostRepository(context).ClearRecommendedPackageAsync([package.Id]);
            await context.SaveChangesAsync();
        }

        // Assert
        await using var check = _db.CreateContext();
        (await check.BlogPosts.FindAsync(post.Id))!.RecommendedPackageId.Should().BeNull();
    }
}
