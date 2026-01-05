using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Products.Category;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Categories.Command.Create;

public class CreateCategoryCommand : CreateCategoryRequest, IRequest<Result<Guid>>
{
}


public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Category>();

            // 1. Logic Check: Does it exist? (Even though DB has unique constraint, this gives a cleaner error message)
            bool exists = await repo.Entities().AnyAsync(x => x.Name == request.Name, ct);
            if (exists)
            {
                return Result<Guid>.Fail($"Category '{request.Name}' already exists.");
            }

            var category = _mapper.Map<Category>(request);

            await repo.AddAsync(category);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(category.Uid, "Category created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
