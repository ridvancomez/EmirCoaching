using EmirCoaching.Business.Mapping;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Dtos;
using EmirCoaching.Business.Services.Abstract;
using EmirCoaching.DataAccess.Repositories.UnitOfWork;
using EmirCoaching.Entities.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace EmirCoaching.Business.Services.Concrete;

public class CertificateService(
    IUnitOfWork unitOfWork,
    DtoMapper mapper,
    IValidator<CreateCertificateRequest> createValidator,
    IValidator<UpdateCertificateRequest> updateValidator,
    IUploadCleanupService uploadCleanup,
    ILogger<CertificateService> logger)
    : CrudService<Certificate, CertificateResponse, CreateCertificateRequest, UpdateCertificateRequest>(
        unitOfWork.Certificates, unitOfWork, mapper, createValidator, updateValidator, logger), ICertificateService
{
    protected override CertificateResponse ToResponse(Certificate certificate) => Mapper.ToResponse(certificate);
    protected override void Apply(CreateCertificateRequest request, Certificate certificate) => Mapper.Apply(request, certificate);

    public async Task<Result<IReadOnlyList<CertificateResponse>>> GetActiveAsync() =>
        Result<IReadOnlyList<CertificateResponse>>.Success(
            (await UnitOfWork.Certificates.GetActiveOrderedAsync()).Select(Mapper.ToResponse).ToList());

    protected override Task<IReadOnlyList<Certificate>> ListAsync() => UnitOfWork.Certificates.GetOrderedAsync();

    protected override Task ReleaseUploadsAsync(IEnumerable<string> paths) => uploadCleanup.DeleteUnusedAsync(paths);
}
