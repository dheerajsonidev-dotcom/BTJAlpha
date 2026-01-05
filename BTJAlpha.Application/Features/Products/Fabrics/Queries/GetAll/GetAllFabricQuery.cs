using AutoMapper;
using MediatR;
using Zenvy.Application.Extensions;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Common;
using Zenvy.Application.Responses.Products.Fabric;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Features.Fabrics.Queries.GetAll;

public class GetAllFabricQuery : PagedRequest, IRequest<Result<PaginatedResult<FabricResponse>>>
{
    // Add properties here if you want search/pagination later
}

public class GetAllFabricQueryHandler : IRequestHandler<GetAllFabricQuery, Result<PaginatedResult<FabricResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllFabricQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<FabricResponse>>> Handle(GetAllFabricQuery request, CancellationToken ct)
    {
        try
        {

            // Returns all active themes (Soft deleted ones are hidden by Global Filter)
            var query = _unitOfWork.Repository<Fabric>()
                .Entities().AsQueryable();


            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x => x.Name.Contains(request.StringSearch));
            }

            query = query.OrderBy(x => x.Name);

            var queryResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
            var result = _mapper.Map<PaginatedResult<FabricResponse>>(queryResult);

            return Result<PaginatedResult<FabricResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<FabricResponse>>.Fail(ex.Message);
        }
    }
}

