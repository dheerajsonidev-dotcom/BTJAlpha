using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.ProductVariants;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.ProductVariants.Command.Create;

public class CreateProductVariantCommand : CreateProductVariantRequest, IRequest<Result<Guid>>
{
}


public class CreateProductVariantCommandHandler : IRequestHandler<CreateProductVariantCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProductVariantCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateProductVariantCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<ProductVariant>();

            // 1. Logic Check: Does it exist? (Even though DB has unique constraint, this gives a cleaner error message)
            //bool exists = await repo.Entities().AnyAsync(x => x.Name == request.Name, ct);
            //if (exists)
            //{
            //    return Result<Guid>.Fail($"ProductVariant '{request.Name}' already exists.");
            //}

            var productVariant = _mapper.Map<ProductVariant>(request);

            await repo.AddAsync(productVariant);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(productVariant.Uid, "ProductVariant created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
