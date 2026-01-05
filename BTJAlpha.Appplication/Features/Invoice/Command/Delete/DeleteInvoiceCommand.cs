using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.Invoices.Command.Delete;

public class DeleteInvoiceCommand : IRequest<Result<int>>
{
    public int Id { get; set; }

    public DeleteInvoiceCommand(int id)
    {
        Id = id;
    }
}

public class DeleteInvoiceCommandHandler
    : IRequestHandler<DeleteInvoiceCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteInvoiceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        DeleteInvoiceCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(request.Id);

            if (invoice == null)
                return Result<int>.Fail("Invoice not found.");

            repo.Delete(invoice);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                invoice.Id,
                "Invoice deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
