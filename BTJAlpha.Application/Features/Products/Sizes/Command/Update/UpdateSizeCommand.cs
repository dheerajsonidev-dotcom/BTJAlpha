using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Size;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Sizes.Command.Update;


public class UpdateSizeCommand : UpdateSizeRequest, IRequest<Result<int>>
{
}

public class UpdateSizeCommandHandler : IRequestHandler<UpdateSizeCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSizeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(UpdateSizeCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Size>();
            var theme = await repo.GetByIdAsync(request.Id);

            if (theme == null) return Result<int>.Fail("Size not found.");

            // 1. Check for duplicate name (excluding current ID)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            if (duplicateExists)
            {
                return Result<int>.Fail($"Another Size with name '{request.Name}' already exists.");
            }

            // 2. Update
            theme.Name = request.Name;
            theme.SortOrder = request.SortOrder;
            theme.SizeType = request.SizeType;



            repo.Update(theme);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(theme.Id, "Size updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}