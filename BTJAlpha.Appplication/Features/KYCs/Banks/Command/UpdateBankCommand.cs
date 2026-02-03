using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.KYCs.Banks.Command;

public class UpdateBankCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string AccountHolderName { get; set; }
    public string AccountNumber { get; set; }
    public string IfscOrSwiftCode { get; set; }
}

public class UpdateBankCommandHandler
    : IRequestHandler<UpdateBankCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateBankCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(UpdateBankCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<UpdateBankCommand>();
            var bank = await repo.GetByIdAsync(request.Id);

            if (bank == null)
                return await Result<Guid>.FailAsync("Bank not found.");

            _mapper.Map(request, bank);

            repo.Update(bank);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(bank.Id, "Bank updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.InnerException?.Message ?? ex.Message);
        }
    }
}
