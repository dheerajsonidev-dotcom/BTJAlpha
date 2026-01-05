using AutoMapper;
using MediatR;
using Zenvy.Application.Extensions;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Common;
using Zenvy.Application.Responses.Products;
using Zenvy.Application.Responses.Products.Categories;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Categories.Queries.GetAll;

public class GetAllProductVariantQuery : PagedRequest, IRequest<Result<PaginatedResult<ProductResponse>>>
{
    // Add properties here if you want search/pagination later
}

public class GetAllProductVariantQueryHandler : IRequestHandler<GetAllProductVariantQuery, Result<PaginatedResult<ProductResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllProductVariantQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<ProductResponse>>> Handle(GetAllProductVariantQuery request, CancellationToken ct)
    {
        try
        {

            // Returns all active themes (Soft deleted ones are hidden by Global Filter)
            var query = _unitOfWork.Repository<Category>()
                .Entities().AsQueryable();


            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x => x.Name.Contains(request.StringSearch));
            }

            query = query.OrderBy(x => x.Name);

            var queryResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
            var result = _mapper.Map<PaginatedResult<ProductResponse>>(queryResult);

            return Result<PaginatedResult<ProductResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<ProductResponse>>.Fail(ex.Message);
        }
    }
}

