using AutoMapper;
using MediatR;
using Zenvy.Application.Extensions;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Common;
using Zenvy.Application.Responses.Products.Brands;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Brands.Queries.GetAll;

public class GetAllBrandQuery : PagedRequest, IRequest<Result<PaginatedResult<BrandResponse>>>
{
    // Add properties here if you want search/pagination later
}

public class GetAllBrandQueryHandler : IRequestHandler<GetAllBrandQuery, Result<PaginatedResult<BrandResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllBrandQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<BrandResponse>>> Handle(GetAllBrandQuery request, CancellationToken ct)
    {
        try
        {

            // Returns all active themes (Soft deleted ones are hidden by Global Filter)
            var query = _unitOfWork.Repository<Brand>()
                .Entities().AsQueryable();


            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x => x.Name.Contains(request.StringSearch));
            }

            query = query.OrderBy(x => x.Name);

            var queryResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
            var result = _mapper.Map<PaginatedResult<BrandResponse>>(queryResult);

            return Result<PaginatedResult<BrandResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<BrandResponse>>.Fail(ex.Message);
        }
    }
}

