using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Size;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Sizes.Command.Create;

public class CreateSizeCommand : CreateSizeRequest, IRequest<Result<Guid>>
{
}


public class CreateSizeCommandHandler : IRequestHandler<CreateSizeCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateSizeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateSizeCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Size>();

            // 1. Logic Check: Does it exist? (Even though DB has unique constraint, this gives a cleaner error message)
            bool exists = await repo.Entities().AnyAsync(x => x.Name == request.Name, ct);
            if (exists)
            {
                return Result<Guid>.Fail($"Size '{request.Name}' already exists.");
            }

            var Size = _mapper.Map<Size>(request);

            await repo.AddAsync(Size);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(Size.Uid, "Size created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
