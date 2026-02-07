using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Clients;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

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
            // 1. Base Query with Includes
            var query = _unitOfWork.Repository<Client>()
                .Entities()
                .Include(x => x.Address)
                .Include(x => x.Kyc)
                    .ThenInclude(k => k.Bank)
                .AsNoTracking() // 🚀 CRITICAL: Improves performance for read-only queries
                .AsQueryable();

            // 2. 🔍 Robust Search (Name, Company, or Email)
            if (!string.IsNullOrWhiteSpace(request.StringSearch))
            {
                var search = request.StringSearch.ToLower().Trim();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(search) ||
                    x.Company.ToLower().Contains(search) ||
                    x.Email.ToLower().Contains(search));
            }

            // 3. 🔢 Sorting (Newest clients first is usually better for Agencies)
            query = query.OrderByDescending(x => x.CreatedOn);

            // 4. 📄 Paginate and Map
            // Using the overload that maps directly during pagination is most efficient
            var queryResult = await query
                  .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var paginatedResult = _mapper
                .Map<PaginatedResult<ClientResponse>>(queryResult);

            return await Result<PaginatedResult<ClientResponse>>.SuccessAsync(paginatedResult);
        }
        catch (Exception ex)
        {
            // Log the actual exception here
            return await Result<PaginatedResult<ClientResponse>>.FailAsync($"Failed to retrieve clients: {ex.Message}");
        }
    }
}
