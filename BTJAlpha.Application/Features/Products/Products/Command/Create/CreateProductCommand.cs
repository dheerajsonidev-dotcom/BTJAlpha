using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Products;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Products.Command.Create;

public class CreateProductCommand : CreateProductRequest, IRequest<Result<Guid>>
{
}


public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Product>();

            // 1. Logic Check: Does it exist? (Even though DB has unique constraint, this gives a cleaner error message)
            bool exists = await repo.Entities().AnyAsync(x => x.Name == request.Name, ct);
            if (exists)
            {
                return Result<Guid>.Fail($"Product '{request.Name}' already exists.");
            }

            var product = _mapper.Map<Product>(request);


            await repo.AddAsync(product);


            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(product.Uid, "Product created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
