using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Products;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Products.Command.Update;


public class UpdateProductCommand : UpdateProductRequest, IRequest<Result<int>>
{
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = await repo.GetByIdAsync(request.Id);

            if (product == null) return Result<int>.Fail("Product not found.");

            // 1. Check for duplicate name (excluding current ID)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            if (duplicateExists)
            {
                return Result<int>.Fail($"Another product with name '{request.Name}' already exists.");
            }

            // 2. Update
            product.Name = request.Name;
           

            repo.Update(product);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(product.Id, "Product updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}