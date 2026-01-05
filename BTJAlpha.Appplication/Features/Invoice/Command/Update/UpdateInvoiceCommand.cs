using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoices;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.Invoices.Command.Update;

public class UpdateInvoiceCommand
    : UpdateInvoiceRequest, IRequest<Result<int>>
{
}

public class UpdateInvoiceCommandHandler
    : IRequestHandler<UpdateInvoiceCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInvoiceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        UpdateInvoiceCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(request.Id);

            if (invoice == null)
                return Result<int>.Fail("Invoice not found.");

            invoice.Name = request.Name;
            invoice.Service = request.Service;
            invoice.Date = request.Date;
            invoice.IsActive = request.IsActive;

            repo.Update(invoice);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                invoice.Id,
                "Invoice updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
