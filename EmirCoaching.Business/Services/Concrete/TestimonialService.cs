using EmirCoaching.Business.Mapping;
using EmirCoaching.Business.Common;
using EmirCoaching.Business.Dtos;
using EmirCoaching.Business.Services.Abstract;
using EmirCoaching.DataAccess.Repositories.UnitOfWork;
using EmirCoaching.Entities.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace EmirCoaching.Business.Services.Concrete;

public class TestimonialService(
    IUnitOfWork unitOfWork,
    DtoMapper mapper,
    IValidator<CreateTestimonialRequest> createValidator,
    IValidator<UpdateTestimonialRequest> updateValidator,
    ILogger<TestimonialService> logger)
    : CrudService<Testimonial, TestimonialResponse, CreateTestimonialRequest, UpdateTestimonialRequest>(
        unitOfWork.Testimonials, unitOfWork, mapper, createValidator, updateValidator, logger), ITestimonialService
{
    protected override TestimonialResponse ToResponse(Testimonial testimonial) => Mapper.ToResponse(testimonial);
    protected override void Apply(CreateTestimonialRequest request, Testimonial testimonial) => Mapper.Apply(request, testimonial);

    public async Task<Result<IReadOnlyList<TestimonialResponse>>> GetAllAsync(int? packageId) =>
        Result<IReadOnlyList<TestimonialResponse>>.Success(
            (await UnitOfWork.Testimonials.GetOrderedAsync(packageId)).Select(Mapper.ToResponse).ToList());

    public async Task<Result<IReadOnlyList<TestimonialResponse>>> GetHomeAsync() =>
        Result<IReadOnlyList<TestimonialResponse>>.Success(
            (await UnitOfWork.Testimonials.GetHomeAsync()).Select(Mapper.ToResponse).ToList());

    protected override Task<IReadOnlyList<Testimonial>> ListAsync() => UnitOfWork.Testimonials.GetOrderedAsync();

    protected override async Task<Result> CheckAsync(CreateTestimonialRequest request, int? id) =>
        await UnitOfWork.Packages.GetByIdAsync(request.PackageId) is null
            ? Result.Invalid("Seçilen paket bulunamadı.")
            : Result.Success();
}
