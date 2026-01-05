using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Clients;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;

namespace BTJAlpha.Application.Features.Clients.Queries.GetAll;

public class GetAllClientQuery
    : PagedRequest, IRequest<Result<PaginatedResult<ClientResponse>>>
{
    // Add properties here if you want search/pagination later
}

public class GetAllClientQueryHandler
    : IRequestHandler<GetAllClientQuery, Result<PaginatedResult<ClientResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllClientQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<ClientResponse>>> Handle(
        GetAllClientQuery request,
        CancellationToken ct)
    {
        try
        {
            // Returns all active clients (Soft deleted ones hidden by Global Filter)
            var query = _unitOfWork.Repository<Client>()
                .Entities()
                .AsQueryable();

            // 🔍 Search (by Name, Company, or Email)
            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x =>
                    x.Name.Contains(request.StringSearch) ||
                    x.Company.Contains(request.StringSearch) ||
                    x.Email.Contains(request.StringSearch));
            }

            // 🔢 Sort
            query = query.OrderBy(x => x.Company);

            // 📄 Pagination
            var queryResult = await query
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var result = _mapper
                .Map<PaginatedResult<ClientResponse>>(queryResult);

            return Result<PaginatedResult<ClientResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<ClientResponse>>.Fail(ex.Message);
        }
    }
}
