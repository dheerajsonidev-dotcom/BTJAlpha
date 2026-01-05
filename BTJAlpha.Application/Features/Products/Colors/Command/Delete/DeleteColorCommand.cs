using MediatR;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Colors.Command.Delete;

public class DeleteColorCommand : IRequest<Result<int>>
{
    public int Id { get; set; }
}

public class DeleteColorCommandHandler : IRequestHandler<DeleteColorCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteColorCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(DeleteColorCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Color>();
            var Color = await repo.GetByIdAsync(request.Id);

            if (Color == null) return Result<int>.Fail("Color not found.");

            // Soft Delete via Repo (The Context handles IsDeleted = true)
            repo.Delete(Color);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(Color.Id, "Color deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
