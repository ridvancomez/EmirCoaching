using EmirCoaching.Business.Mapping;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Dtos;
using EmirCoaching.Business.Services.Abstract;
using EmirCoaching.DataAccess.Repositories.UnitOfWork;
using EmirCoaching.Entities.Common;
using EmirCoaching.Entities.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace EmirCoaching.Business.Services.Concrete;

// Elle girilen postlar (YouTube). Instagram senkronu ayrı bir iş olarak eklenecek.
public class SocialPostService(
    IUnitOfWork unitOfWork,
    DtoMapper mapper,
    IValidator<CreateSocialPostRequest> createValidator,
    IValidator<UpdateSocialPostRequest> updateValidator,
    IUploadCleanupService uploadCleanup,
    ILogger<SocialPostService> logger)
    : CrudService<SocialPost, SocialPostResponse, CreateSocialPostRequest, UpdateSocialPostRequest>(
        unitOfWork.SocialPosts, unitOfWork, mapper, createValidator, updateValidator, logger), ISocialPostService
{
    protected override SocialPostResponse ToResponse(SocialPost socialPost) => Mapper.ToResponse(socialPost);
    protected override void Apply(CreateSocialPostRequest request, SocialPost socialPost) => Mapper.Apply(request, socialPost);

    private const int MaxCount = 12;

    public async Task<Result<IReadOnlyList<SocialPostResponse>>> GetActiveByPlatformAsync(SocialPlatform platform, int count)
    {
        var posts = await UnitOfWork.SocialPosts.GetActiveByPlatformAsync(platform, Math.Clamp(count, 1, MaxCount));
        return Result<IReadOnlyList<SocialPostResponse>>.Success((posts).Select(Mapper.ToResponse).ToList());
    }

    protected override Task<IReadOnlyList<SocialPost>> ListAsync() => UnitOfWork.SocialPosts.GetOrderedAsync();

    protected override Task ReleaseUploadsAsync(IEnumerable<string> paths) => uploadCleanup.DeleteUnusedAsync(paths);
}
