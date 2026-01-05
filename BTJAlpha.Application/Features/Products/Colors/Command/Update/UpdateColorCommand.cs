using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Colors;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Colors.Command.Update;


public class UpdateColorCommand : UpdateColorRequest, IRequest<Result<int>>
{
}

public class UpdateColorCommandHandler : IRequestHandler<UpdateColorCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateColorCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(UpdateColorCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Color>();
            var color = await repo.GetByIdAsync(request.Id);

            if (color == null) return Result<int>.Fail("Color not found.");

            // 1. Check for duplicate name (excluding current ID)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            if (duplicateExists)
            {
                return Result<int>.Fail($"Another Color with name '{request.Name}' already exists.");
            }

            // 2. Update
            color.Name = request.Name;
            color.HexCode = request.HexCode;

            repo.Update(color);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(color.Id, "Color updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}