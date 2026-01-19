using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Domain.Enums;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Invoices.Command.Create;

public class CreateInvoiceCommand
    : CreateInvoiceRequest, IRequest<Result<Guid>>
{
}

public class CreateInvoiceCommandHandler
    : IRequestHandler<CreateInvoiceCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateInvoiceCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        CreateInvoiceCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Invoice>();

            // 1. Generate Sequential Invoice Number (BTJ-INV-0001)
            var lastNumber = await repo.Entities()
                .OrderByDescending(x => x.CreatedOn)
                .Select(x => x.InvoiceNumber)
                .FirstOrDefaultAsync(ct);

            int nextSeq = 1;
            if (!string.IsNullOrEmpty(lastNumber))
            {
                var parts = lastNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastVal))
                    nextSeq = lastVal + 1;
            }
            string invoiceNo = $"BTJ-INV-{nextSeq:D4}";

            // 2. Map and Initialize
            var invoice = _mapper.Map<Invoice>(request);
            invoice.InvoiceNumber = invoiceNo;
            invoice.Status = InvoiceStatus.Draft;
            invoice.Id = Guid.NewGuid();

            // Link Items
            foreach (var item in invoice.InvoiceItems)
            {
                item.Id = Guid.NewGuid();
                item.InvoiceId = invoice.Id;
            }

            await repo.AddAsync(invoice);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(invoice.Id, $"Invoice {invoiceNo} created.");
        }
        catch (Exception ex)
        {
            return await Result<Guid>.FailAsync(ex.Message);
        }
    }
}
