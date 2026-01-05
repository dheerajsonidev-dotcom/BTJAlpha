using MediatR;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.ProductVariants.Command.Delete;

public class DeleteProductVariantCommand : IRequest<Result<int>>
{
    public int Id { get; set; }
}

public class DeleteProductVariantCommandHandler : IRequestHandler<DeleteProductVariantCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductVariantCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(DeleteProductVariantCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Category>();
            var category = await repo.GetByIdAsync(request.Id);

            if (category == null) return Result<int>.Fail("Category not found.");

            // Soft Delete via Repo (The Context handles IsDeleted = true)
            repo.Delete(category);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(category.Id, "Category deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
