using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Colors;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Colors.Command.Create;

public class CreateColorCommand : CreateColorRequest, IRequest<Result<Guid>>
{
}


public class CreateColorCommandHandler : IRequestHandler<CreateColorCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateColorCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateColorCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Color>();

            // 1. Logic Check: Does it exist? (Even though DB has unique constraint, this gives a cleaner error message)
            bool exists = await repo.Entities().AnyAsync(x => x.Name == request.Name, ct);
            if (exists)
            {
                return Result<Guid>.Fail($"Color '{request.Name}' already exists.");
            }

            var Color = _mapper.Map<Color>(request);

            await repo.AddAsync(Color);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(Color.Uid, "Color created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
