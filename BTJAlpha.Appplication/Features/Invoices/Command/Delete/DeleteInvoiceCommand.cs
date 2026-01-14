using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Invoices.Command.Delete;

public class DeleteInvoiceCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }

    public DeleteInvoiceCommand(Guid id)
    {
        Id = id;
    }
}

public class DeleteInvoiceCommandHandler
    : IRequestHandler<DeleteInvoiceCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteInvoiceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        DeleteInvoiceCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(request.Id);

            if (invoice == null)
                return Result<Guid>.Fail("Invoice not found.");

            repo.Delete(invoice);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                invoice.Id,
                "Invoice deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
