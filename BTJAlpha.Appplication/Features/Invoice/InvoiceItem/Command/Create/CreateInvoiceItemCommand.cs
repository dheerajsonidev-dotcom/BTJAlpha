using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice.InvoiceItem;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.invoice.InvoiceItems.Command.Create;

public class CreateInvoiceItemCommand
    : CreateInvoiceItemRequest, IRequest<Result<Guid>>
{
}

public class CreateInvoiceItemCommandHandler
    : IRequestHandler<CreateInvoiceItemCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateInvoiceItemCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        CreateInvoiceItemCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<InvoiceItem>();

            var item = _mapper.Map<InvoiceItem>(request);
            item.Uid = Guid.NewGuid();

            await repo.AddAsync(item);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                item.Uid,
                "Invoice item created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
