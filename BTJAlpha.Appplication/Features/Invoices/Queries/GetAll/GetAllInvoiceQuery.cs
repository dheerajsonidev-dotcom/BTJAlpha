using AutoMapper;
using BTJAAlpha.Application.Responses.Invoice;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Invoices.Queries.GetAll;

public class GetAllInvoiceQuery
    : PagedRequest, IRequest<Result<PaginatedResult<InvoiceResponse>>>
{
}

public class GetAllInvoiceQueryHandler
    : IRequestHandler<GetAllInvoiceQuery, Result<PaginatedResult<InvoiceResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllInvoiceQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<InvoiceResponse>>> Handle(
    GetAllInvoiceQuery request,
    CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<Invoice>()
                .Entities()
                .Include(x => x.InvoiceItems)          // ✅ this loads invoice items
                .Include(x => x.Client)
                .Include(x => x.Project)
                .OrderByDescending(x => x.CreatedOn);

            // ✅ THIS already returns PaginatedResult<Invoice>
            var pagedInvoices = await query
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            // ✅ Map PaginatedResult<Invoice> → PaginatedResult<InvoiceResponse>
            var result = _mapper.Map<PaginatedResult<InvoiceResponse>>(pagedInvoices);

            return Result<PaginatedResult<InvoiceResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<InvoiceResponse>>.Fail(ex.Message);
        }
    }
}
