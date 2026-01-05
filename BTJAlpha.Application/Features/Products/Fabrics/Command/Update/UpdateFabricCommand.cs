using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Fabric;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Fabrics.Command.Update;


public class UpdateFabricCommand : UpdateFabricRequest, IRequest<Result<int>>
{
}

public class UpdateFabricCommandHandler : IRequestHandler<UpdateFabricCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFabricCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(UpdateFabricCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Fabric>();
            var theme = await repo.GetByIdAsync(request.Id);

            if (theme == null) return Result<int>.Fail("Fabric not found.");

            // 1. Check for duplicate name (excluding current ID)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            if (duplicateExists)
            {
                return Result<int>.Fail($"Another Fabric with name '{request.Name}' already exists.");
            }

            // 2. Update
            theme.Name = request.Name;
            theme.Description = request.Description;




            repo.Update(theme);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(theme.Id, "Fabric updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}