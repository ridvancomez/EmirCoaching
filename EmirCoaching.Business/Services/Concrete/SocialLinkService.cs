using EmirCoaching.Business.Mapping;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Dtos;
using EmirCoaching.Business.Services.Abstract;
using EmirCoaching.DataAccess.Repositories.UnitOfWork;
using EmirCoaching.Entities.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace EmirCoaching.Business.Services.Concrete;

public class SocialLinkService(
    IUnitOfWork unitOfWork,
    DtoMapper mapper,
    IValidator<CreateSocialLinkRequest> createValidator,
    IValidator<UpdateSocialLinkRequest> updateValidator,
    ILogger<SocialLinkService> logger)
    : CrudService<SocialLink, SocialLinkResponse, CreateSocialLinkRequest, UpdateSocialLinkRequest>(
        unitOfWork.SocialLinks, unitOfWork, mapper, createValidator, updateValidator, logger), ISocialLinkService
{
    protected override SocialLinkResponse ToResponse(SocialLink socialLink) => Mapper.ToResponse(socialLink);
    protected override void Apply(CreateSocialLinkRequest request, SocialLink socialLink) => Mapper.Apply(request, socialLink);

    public async Task<Result<IReadOnlyList<SocialLinkResponse>>> GetActiveAsync() =>
        Result<IReadOnlyList<SocialLinkResponse>>.Success(
            (await UnitOfWork.SocialLinks.GetActiveOrderedAsync()).Select(Mapper.ToResponse).ToList());

    protected override Task<IReadOnlyList<SocialLink>> ListAsync() => UnitOfWork.SocialLinks.GetOrderedAsync();

    protected override async Task<Result> CheckAsync(CreateSocialLinkRequest request, int? id) =>
        await UnitOfWork.SocialLinks.PlatformExistsAsync(request.Platform, id)
            ? Result.Conflict($"{request.Platform} için zaten bir link var.")
            : Result.Success();
}
