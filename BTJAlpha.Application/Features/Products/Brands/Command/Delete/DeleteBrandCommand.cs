using MediatR;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Brands.Command.Delete;

public class DeleteBrandCommand : IRequest<Result<int>>
{
    public int Id { get; set; }
}

public class DeleteBrandCommandHandler : IRequestHandler<DeleteBrandCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBrandCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(DeleteBrandCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Brand>();
            var brand = await repo.GetByIdAsync(request.Id);

            if (brand == null) return Result<int>.Fail("Brand not found.");

            // Soft Delete via Repo (The Context handles IsDeleted = true)
            repo.Delete(brand);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(brand.Id, "Brand deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
