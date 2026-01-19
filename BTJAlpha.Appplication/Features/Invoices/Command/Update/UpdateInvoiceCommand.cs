using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Invoices.Command.Update;

public class UpdateInvoiceCommand
    : UpdateInvoiceRequest, IRequest<Result<Guid>>
{
}

public class UpdateInvoiceCommandHandler
    : IRequestHandler<UpdateInvoiceCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateInvoiceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        UpdateInvoiceCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Invoice>();

            // 1. Fetch Invoice with Items
            var invoice = await repo.Entities()
                .Include(x => x.InvoiceItems)
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (invoice == null) return await Result<Guid>.FailAsync("Invoice not found.");

            // 2. Map top-level properties
            _mapper.Map(request, invoice);

            // 3. Sync Invoice Items
            // A. Remove items not in request
            var requestItemIds = request.InvoiceItems.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToList();
            var itemsToRemove = invoice.InvoiceItems.Where(x => !requestItemIds.Contains(x.Id)).ToList();
            foreach (var item in itemsToRemove) invoice.InvoiceItems.Remove(item);

            // B. Add or Update items
            foreach (var itemDto in request.InvoiceItems)
            {
                if (itemDto.Id.HasValue && itemDto.Id != Guid.Empty)
                {
                    var existingItem = invoice.InvoiceItems.FirstOrDefault(x => x.Id == itemDto.Id);
                    if (existingItem != null) _mapper.Map(itemDto, existingItem);
                }
                else
                {
                    var newItem = _mapper.Map<InvoiceItem>(itemDto);
                    newItem.Id = Guid.NewGuid();
                    newItem.InvoiceId = invoice.Id;
                    invoice.InvoiceItems.Add(newItem);
                }
            }

             repo.Update(invoice);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(invoice.Id, "Invoice updated successfully.");
        }
        catch (Exception ex)
        {
            return await Result<Guid>.FailAsync(ex.Message);
        }
    }
}
