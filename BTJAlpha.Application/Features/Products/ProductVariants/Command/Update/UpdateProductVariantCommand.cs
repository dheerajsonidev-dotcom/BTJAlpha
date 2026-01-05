using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.ProductVariants;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Categories.Command.Update;


public class UpdateProductVariantCommand : UpdateProductVariantRequest, IRequest<Result<int>>
{
}

public class UpdateProductVariantCommandHandler : IRequestHandler<UpdateProductVariantCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductVariantCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(UpdateProductVariantCommand request, CancellationToken ct)
    {
        try
        {
            //var repo = _unitOfWork.Repository<Category>();
            //var category = await repo.GetByIdAsync(request.Id);

            //if (category == null) return Result<int>.Fail("Category not found.");

            //// 1. Check for duplicate name (excluding current ID)
            //bool duplicateExists = await repo.Entities()
            //    .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            //if (duplicateExists)
            //{
            //    return Result<int>.Fail($"Another Category with name '{request.Name}' already exists.");
            //}

            //// 2. Update
            //category.Name = request.Name;
           

            //repo.Update(category);
            //await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(0, "Category updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}