using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Invoice;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAAlpha.Application.Responses.Invoice;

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
                .Include(x => x.Items)
                .Include(x => x.Client)
                .AsQueryable();

            query = query.OrderByDescending(x => x.CreatedOn);

            var queryResult = await query
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var result = _mapper.Map<PaginatedResult<InvoiceResponse>>(queryResult);

            return Result<PaginatedResult<InvoiceResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<InvoiceResponse>>.Fail(ex.Message);
        }
    }
}
