using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice.InvoiceItem;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.invoice.InvoiceItems.Command.Update;

public class UpdateInvoiceItemCommand
    : UpdateInvoiceItemRequest, IRequest<Result<int>>
{
}
        
public class UpdateInvoiceItemCommandHandler
    : IRequestHandler<UpdateInvoiceItemCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInvoiceItemCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        UpdateInvoiceItemCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<InvoiceItem>();
            var item = await repo.GetByIdAsync(request.Id);

            if (item == null)
                return Result<int>.Fail("Invoice item not found.");

            item.InvoiceId = request.InvoiceId;
            item.Service = request.Service;
            item.Detail = request.Detail;
            item.Cost = request.Cost;
            item.IsActive = request.IsActive;

            repo.Update(item);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                item.Id,
                "Invoice item updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
