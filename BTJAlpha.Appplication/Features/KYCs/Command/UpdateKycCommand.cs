using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.KYCs; // Ensure this is the correct namespace
using BTJAlpha.Domain.Enums;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.KYCs.Command;

public class UpdateKycCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }

    public string CinNumber { get; set; }
    public string PanNumber { get; set; }
    public string GstNumber { get; set; }

    public KycStatus KycStatus { get; set; }
    public string Notes { get; set; }
    public Requests.Kyc.Bank.UpdateBankRequest Bank { get; set; }
}

public class UpdateKycCommandHandler
    : IRequestHandler<UpdateKycCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateKycCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(UpdateKycCommand request, CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<KYC>();
            var kyc = await repo.GetByIdAsync(request.Id);

            if (kyc == null)
                return await Result<Guid>.FailAsync("KYC not found.");

            _mapper.Map(request, kyc);
            kyc.KycStatus = KycStatus.Pending;

            repo.Update(kyc);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(kyc.Id, "KYC updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.InnerException?.Message ?? ex.Message);
        }
    }
}
