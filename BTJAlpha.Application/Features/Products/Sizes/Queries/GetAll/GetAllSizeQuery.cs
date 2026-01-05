using AutoMapper;
using MediatR;
using Zenvy.Application.Extensions;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Common;
using Zenvy.Application.Responses.Products.Size;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Sizes.Queries.GetAll;

public class GetAllSizeQuery : PagedRequest, IRequest<Result<PaginatedResult<SizeResponse>>>
{
    // Add properties here if you want search/pagination later
}

public class GetAllSizeQueryHandler : IRequestHandler<GetAllSizeQuery, Result<PaginatedResult<SizeResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSizeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<SizeResponse>>> Handle(GetAllSizeQuery request, CancellationToken ct)
    {
        try
        {

            // Returns all active themes (Soft deleted ones are hidden by Global Filter)
            var query = _unitOfWork.Repository<Size>()
                .Entities().AsQueryable();


            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x => x.Name.Contains(request.StringSearch));
            }

            query = query.OrderBy(x => x.Name);

            var queryResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
            var result = _mapper.Map<PaginatedResult<SizeResponse>>(queryResult);

            return Result<PaginatedResult<SizeResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<SizeResponse>>.Fail(ex.Message);
        }
    }
}

