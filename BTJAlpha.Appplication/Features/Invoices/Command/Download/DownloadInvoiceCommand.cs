using BTJAlpha.Application.Interfaces.Invoices;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice;
using BTJAlpha.Application.Responses.Invoice;
using BTJAlpha.Application.Responses.Invoive.InvoiceItem;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Invoices.Command.Download;

public class DownloadInvoiceCommand
    : DownloadInvoiceRequest, IRequest<Result<byte[]>>
{
}

public class DownloadInvoiceCommandHandler
    : IRequestHandler<DownloadInvoiceCommand, Result<byte[]>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInvoicePdfService _pdfService;

    public DownloadInvoiceCommandHandler(
        IUnitOfWork unitOfWork,
        IInvoicePdfService pdfService)
    {
        _unitOfWork = unitOfWork;
        _pdfService = pdfService;
    }

    public async Task<Result<byte[]>> Handle(
        DownloadInvoiceCommand request,
        CancellationToken ct)
    {
        var invoice = await _unitOfWork.Repository<Invoice>()
            .Entities()
            .Include(x => x.InvoiceItems)
            .Include(x => x.Client)
            .ThenInclude(c => c.Address)
            .Where(x => x.ClientId == request.ClientId)
            .OrderByDescending(x => x.CreatedOn)
            .FirstOrDefaultAsync(ct);

        if (invoice == null)
            return await Result<byte[]>.FailAsync("Invoice not found");

        decimal subTotal = invoice.InvoiceItems.Sum(x => x.Cost);
        decimal gst = request.IsGstIncluded ? subTotal * 0.18m : 0;
        decimal total = subTotal + gst;

        var pdfModel = new InvoicePdfDto
        {
            InvoiceNumber = invoice.InvoiceNumber,
            IssueDate = invoice.IssueDate,
            ClientName = invoice.Client.Name,
            ClientCompany = invoice.Client.Company,
            ClientAddress = $"{invoice.Client.Address.Street}, " +
                            $"{invoice.Client.Address.City}, " +
                            $"{invoice.Client.Address.State} - {invoice.Client.Address.Pincode}",
            Items = invoice.InvoiceItems.Select(x => new InvoicePdfItemDto
            {
                Service = x.Service,
                Detail = x.Detail,
                Cost = x.Cost
            }).ToList(),
            SubTotal = subTotal,
            GstAmount = gst,
            Total = total,
            IsGstIncluded = request.IsGstIncluded
        };

        var pdfBytes = _pdfService.Generate(pdfModel);

        return await Result<byte[]>.SuccessAsync(pdfBytes);
    }
}
