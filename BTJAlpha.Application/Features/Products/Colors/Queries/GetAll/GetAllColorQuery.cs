using AutoMapper;
using MediatR;
using Zenvy.Application.Extensions;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Common;
using Zenvy.Application.Responses.Products.Colors;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Colors.Queries.GetAll;

public class GetAllColorQuery : PagedRequest, IRequest<Result<PaginatedResult<ColorResponse>>>
{
    // Add properties here if you want search/pagination later
}

public class GetAllColorQueryHandler : IRequestHandler<GetAllColorQuery, Result<PaginatedResult<ColorResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllColorQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<ColorResponse>>> Handle(GetAllColorQuery request, CancellationToken ct)
    {
        try
        {

            // Returns all active themes (Soft deleted ones are hidden by Global Filter)
            var query = _unitOfWork.Repository<Color>()
                .Entities().AsQueryable();


            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x => x.Name.Contains(request.StringSearch));
            }

            query = query.OrderBy(x => x.Name);

            var queryResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
            var result = _mapper.Map<PaginatedResult<ColorResponse>>(queryResult);

            return Result<PaginatedResult<ColorResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<ColorResponse>>.Fail(ex.Message);
        }
    }
}

