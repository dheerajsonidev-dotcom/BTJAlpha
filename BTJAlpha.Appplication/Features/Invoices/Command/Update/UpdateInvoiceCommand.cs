using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Invoices.Command.Update;

public class UpdateInvoiceCommand
    : UpdateInvoiceRequest, IRequest<Result<Guid>>
{
}

public class UpdateInvoiceCommandHandler
    : IRequestHandler<UpdateInvoiceCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInvoiceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        UpdateInvoiceCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(request.Id);

            if (invoice == null)
                return Result<Guid>.Fail("Invoice not found.");

            invoice.InvoiceNumber = request.Name;
            invoice.Service = request.Service;
            invoice.InvoiceDate = request.Date;

            repo.Update(invoice);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                invoice.Id,
                "Invoice updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
