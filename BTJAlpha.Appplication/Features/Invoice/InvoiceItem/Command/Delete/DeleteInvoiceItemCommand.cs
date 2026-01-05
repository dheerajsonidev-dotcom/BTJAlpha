using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.invoice.InvoiceItems.Command.Delete;

public class DeleteInvoiceItemCommand : IRequest<Result<int>>
{
    public int Id { get; set; }

    public DeleteInvoiceItemCommand(int id)
    {
        Id = id;
    }
}

public class DeleteInvoiceItemCommandHandler
    : IRequestHandler<DeleteInvoiceItemCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteInvoiceItemCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        DeleteInvoiceItemCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<InvoiceItem>();
            var item = await repo.GetByIdAsync(request.Id);

            if (item == null)
                return Result<int>.Fail("Invoice item not found.");

            repo.Delete(item);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                item.Id,
                "Invoice item deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
