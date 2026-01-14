using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Invoices.InvoiceItems.Command.Update;

public class UpdateInvoiceItemCommand
    : UpdateInvoiceRequest, IRequest<Result<Guid>>
{
}
        
public class UpdateInvoiceItemCommandHandler
    : IRequestHandler<UpdateInvoiceItemCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInvoiceItemCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        UpdateInvoiceItemCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<InvoiceItem>();
            var item = await repo.GetByIdAsync(request.Id);

            if (item == null)
                return Result<Guid>.Fail("Invoice item not found.");

            //item.InvoiceId = request.InvoiceId;
            //item.Service = request.Service;
            //item.Detail = request.Detail;
            //item.Cost = request.Cost;

            repo.Update(item);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                item.Id,
                "Invoice item updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
