using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Invoice.InvoiceItem;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;

namespace BTJAlpha.Application.Features.InvoiceItems.Queries.GetAll;

public class GetAllInvoiceItemQuery
    : PagedRequest, IRequest<Result<PaginatedResult<InvoiceItemResponse>>>
{
    public int? InvoiceId { get; set; }
}

public class GetAllInvoiceItemQueryHandler
    : IRequestHandler<GetAllInvoiceItemQuery, Result<PaginatedResult<InvoiceItemResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllInvoiceItemQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<InvoiceItemResponse>>> Handle(
        GetAllInvoiceItemQuery request,
        CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<InvoiceItem>()
                .Entities()
                .AsQueryable();

            if (request.InvoiceId.HasValue)
                query = query.Where(x => x.InvoiceId == request.InvoiceId);

            query = query.OrderByDescending(x => x.CreatedOn);

            var queryResult = await query
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var result = _mapper.Map<PaginatedResult<InvoiceItemResponse>>(queryResult);

            return Result<PaginatedResult<InvoiceItemResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<InvoiceItemResponse>>.Fail(ex.Message);
        }
    }
}
