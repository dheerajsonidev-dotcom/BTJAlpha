using AutoMapper;
using MediatR;
using Zenvy.Application.Extensions;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Common;
using Zenvy.Application.Responses.Products.Categories;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Categories.Queries.GetAll;

public class GetAllCategoryQuery : PagedRequest, IRequest<Result<PaginatedResult<CategoryResponse>>>
{
    // Add properties here if you want search/pagination later
}

public class GetAllCategoryQueryHandler : IRequestHandler<GetAllCategoryQuery, Result<PaginatedResult<CategoryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllCategoryQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<CategoryResponse>>> Handle(GetAllCategoryQuery request, CancellationToken ct)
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
            var result = _mapper.Map<PaginatedResult<CategoryResponse>>(queryResult);

            return Result<PaginatedResult<CategoryResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<CategoryResponse>>.Fail(ex.Message);
        }
    }
}

