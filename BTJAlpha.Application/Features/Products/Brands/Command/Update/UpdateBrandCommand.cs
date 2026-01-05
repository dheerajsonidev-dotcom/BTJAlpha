using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Brands;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Brands.Command.Update;


public class UpdateBrandCommand : UpdateBrandRequest, IRequest<Result<int>>
{
}

public class UpdateBrandCommandHandler : IRequestHandler<UpdateBrandCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBrandCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(UpdateBrandCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Brand>();
            var brand = await repo.GetByIdAsync(request.Id);

            if (brand == null) return Result<int>.Fail("Brand not found.");

            // 1. Check for duplicate name (excluding current ID)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            if (duplicateExists)
            {
                return Result<int>.Fail($"Another brand with name '{request.Name}' already exists.");
            }

            // 2. Update
            brand.Name = request.Name;
            brand.Slug = request.Slug;  
            brand.LogoUrl = request.LogoUrl;
            brand.IsActive = request.IsActive;


            repo.Update(brand);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(brand.Id, "Brand updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}