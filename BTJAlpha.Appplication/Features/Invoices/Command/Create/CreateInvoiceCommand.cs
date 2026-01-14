using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Invoice;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Invoices.Command.Create;

public class CreateInvoiceCommand
    : CreateInvoiceRequest, IRequest<Result<Guid>>
{
}

public class CreateInvoiceCommandHandler
    : IRequestHandler<CreateInvoiceCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateInvoiceCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        CreateInvoiceCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Invoice>();

            var invoice = _mapper.Map<Invoice>(request);

            //if (invoice.Items != null && invoice.Items.Any())
            //{
            //    foreach (var item in invoice.Items)
            //    {
            //        item.InvoiceId = invoice.Id; // EF-generated Id
            //    }
            //}

            await repo.AddAsync(invoice);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                invoice.Id,
                "Invoice created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
