using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Invoices.InvoiceItems.Command.Delete;

public class DeleteInvoiceItemCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }

    public DeleteInvoiceItemCommand(Guid id)
    {
        Id = id;
    }
}

public class DeleteInvoiceItemCommandHandler
    : IRequestHandler<DeleteInvoiceItemCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteInvoiceItemCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        DeleteInvoiceItemCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<InvoiceItem>();
            var item = await repo.GetByIdAsync(request.Id);

            if (item == null)
                return Result<Guid>.Fail("Invoice item not found.");

            repo.Delete(item);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                item.Id,
                "Invoice item deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
