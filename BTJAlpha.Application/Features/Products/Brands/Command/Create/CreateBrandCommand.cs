using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Brands;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Brands.Command.Create;

public class CreateBrandCommand : CreateBrandRequest, IRequest<Result<Guid>>
{
}


public class CreateBrandCommandHandler : IRequestHandler<CreateBrandCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateBrandCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateBrandCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Brand>();

            // 1. Logic Check: Does it exist? (Even though DB has unique constraint, this gives a cleaner error message)
            bool exists = await repo.Entities().AnyAsync(x => x.Name == request.Name, ct);
            if (exists)
            {
                return Result<Guid>.Fail($"Brand '{request.Name}' already exists.");
            }

            var brand = _mapper.Map<Brand>(request);

            await repo.AddAsync(brand);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(brand.Uid, "Brand created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
