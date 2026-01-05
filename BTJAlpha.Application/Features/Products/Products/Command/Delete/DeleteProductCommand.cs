using MediatR;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Products.Command.Delete;

public class DeleteProductCommand : IRequest<Result<int>>
{
    public int Id { get; set; }
}

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(DeleteProductCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = await repo.GetByIdAsync(request.Id);

            if (product == null) return Result<int>.Fail("Product not found.");

            // Soft Delete via Repo (The Context handles IsDeleted = true)
            repo.Delete(product);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(product.Id, "Product deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
