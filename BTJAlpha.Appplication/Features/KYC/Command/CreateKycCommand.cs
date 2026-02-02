using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Kyc.Bank;
using BTJAlpha.Domain.Entities.KYC;
using BTJAlpha.Domain.Enums;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.KYC.Command;

public class CreateKycCommand : IRequest<Result<Guid>>
{
    public Guid ClientId { get; set; }
    public string CinNumber { get; set; }
    public string PanNumber { get; set; }
    public string GstNumber { get; set; }
    public CreateBankRequest Bank { get; set; }
}

public class CreateKycCommandHandler
    : IRequestHandler<CreateKycCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateKycCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateKycCommand request, CancellationToken ct)
    {
        try
        {
            var kycRepo = _unitOfWork.Repository<BTJAlpha.Domain.Entities.KYC.KYC>();
            var bankRepo = _unitOfWork.Repository<BTJAlpha.Domain.Entities.KYC.Bank>();

            // ❌ Prevent duplicate KYC
            if (await kycRepo.Entities()
                .AnyAsync(x => x.ClientId == request.ClientId, ct))
            {
                return await Result<Guid>.FailAsync(
                    "KYC already exists for this client."
                );
            }

            // ✅ Create Bank FIRST
            var bank = _mapper.Map<BTJAlpha.Domain.Entities.KYC.Bank>(request.Bank);
            await bankRepo.AddAsync(bank, ct);

            // ✅ Create KYC
            var kyc = _mapper.Map<BTJAlpha.Domain.Entities.KYC.KYC>(request);
            kyc.KycStatus = KycStatus.Pending;

            await kycRepo.AddAsync(kyc, ct);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(
                kyc.Id,
                "KYC created successfully."
            );
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(
                ex.InnerException?.Message ?? ex.Message
            );
        }
    }
}
