using MediatR;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Fabrics.Command.Delete;

public class DeleteFabricCommand : IRequest<Result<int>>
{
    public int Id { get; set; }
}

public class DeleteFabricCommandHandler : IRequestHandler<DeleteFabricCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteFabricCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(DeleteFabricCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Fabric>();
            var Fabric = await repo.GetByIdAsync(request.Id);

            if (Fabric == null) return Result<int>.Fail("Fabric not found.");

            // Soft Delete via Repo (The Context handles IsDeleted = true)
            repo.Delete(Fabric);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(Fabric.Id, "Fabric deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
