using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Fabric;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Fabrics.Command.Create;

public class CreateFabricCommand : CreateFabricRequest, IRequest<Result<Guid>>
{
}


public class CreateFabricCommandHandler : IRequestHandler<CreateFabricCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateFabricCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateFabricCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Fabric>();

            // 1. Logic Check: Does it exist? (Even though DB has unique constraint, this gives a cleaner error message)
            bool exists = await repo.Entities().AnyAsync(x => x.Name == request.Name, ct);
            if (exists)
            {
                return Result<Guid>.Fail($"Fabric '{request.Name}' already exists.");
            }

            var Fabric = _mapper.Map<Fabric>(request);

            await repo.AddAsync(Fabric);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(Fabric.Uid, "Fabric created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
