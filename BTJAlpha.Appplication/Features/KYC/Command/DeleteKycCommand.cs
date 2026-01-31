using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Domain.Entities.KYC;

namespace BTJAlpha.Application.Features.Kyc.Command.Delete;

public class DeleteKycCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
}

public class DeleteKycCommandHandler
    : IRequestHandler<DeleteKycCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteKycCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(DeleteKycCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<BTJAlpha.Domain.Entities.KYC.KYC>();
            var kyc = await repo.GetByIdAsync(request.Id);

            if (kyc == null)
                return await Result<Guid>.FailAsync("KYC not found.");

            repo.Delete(kyc);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(request.Id, "KYC deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.InnerException?.Message ?? ex.Message);
        }
    }
}
