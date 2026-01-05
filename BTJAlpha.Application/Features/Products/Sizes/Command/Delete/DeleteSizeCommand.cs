using MediatR;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Sizes.Command.Delete;

public class DeleteSizeCommand : IRequest<Result<int>>
{
    public int Id { get; set; }
}

public class DeleteSizeCommandHandler : IRequestHandler<DeleteSizeCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSizeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(DeleteSizeCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Size>();
            var Size = await repo.GetByIdAsync(request.Id);

            if (Size == null) return Result<int>.Fail("Size not found.");

            // Soft Delete via Repo (The Context handles IsDeleted = true)
            repo.Delete(Size);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(Size.Id, "Size deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
