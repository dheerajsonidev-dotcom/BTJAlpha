using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Shared.Wrapper;
using MediatR;

using BankEntity = BTJAlpha.Domain.Entities.KYC.Bank;


namespace BTJAlpha.Application.Features.KYC.Bank.Command.Delete;

public class DeleteBankCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
}

public class DeleteBankCommandHandler
    : IRequestHandler<DeleteBankCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBankCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(DeleteBankCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<BankEntity>();
            var bank = await repo.GetByIdAsync(request.Id);

            if (bank == null)
                return await Result<Guid>.FailAsync("Bank not found.");

            repo.Delete(bank);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(request.Id, "Bank deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.InnerException?.Message ?? ex.Message);
        }
    }
}
