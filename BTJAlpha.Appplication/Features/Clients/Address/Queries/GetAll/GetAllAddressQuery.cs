using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Clients.Address;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using System.Net;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;

namespace BTJAlpha.Application.Features.Clients.Addresses.Queries.GetAll;

public class GetAllAddressQuery
    : PagedRequest, IRequest<Result<PaginatedResult<AddressResponse>>>
{
    public int? ClientId { get; set; }
}

public class GetAllAddressQueryHandler
    : IRequestHandler<GetAllAddressQuery, Result<PaginatedResult<AddressResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllAddressQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<AddressResponse>>> Handle(
        GetAllAddressQuery request,
        CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<Address>()
                .Entities()
                .AsQueryable();

            if (request.ClientId.HasValue)
            {
                query = query.Where(x => x.ClientId == request.ClientId);
            }

            query = query.OrderByDescending(x => x.CreatedOn);

            var queryResult = await query
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var result = _mapper.Map<PaginatedResult<AddressResponse>>(queryResult);

            return Result<PaginatedResult<AddressResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<AddressResponse>>.Fail(ex.Message);
        }
    }
}
