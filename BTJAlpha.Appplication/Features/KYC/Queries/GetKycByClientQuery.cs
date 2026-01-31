using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Responses.Kyc;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.KYC;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Kyc.Queries.GetByClient;

public class GetKycByClientQuery : IRequest<Result<KycResponse>>
{
    public Guid ClientId { get; set; }
}

public class GetKycByClientQueryHandler
    : IRequestHandler<GetKycByClientQuery, Result<KycResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetKycByClientQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<KycResponse>> Handle(
        GetKycByClientQuery request,
        CancellationToken ct)
    {
        try
        {
            var kyc = await _unitOfWork.Repository<BTJAlpha.Domain.Entities.KYC.KYC>()
                .Entities()
                .Include(x => x.Bank)
                .Include(x => x.Client)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ClientId == request.ClientId, ct);

            if (kyc == null)
                return await Result<KycResponse>.FailAsync("KYC not found for this client.");

            return await Result<KycResponse>.SuccessAsync(
                _mapper.Map<KycResponse>(kyc));
        }
        catch (Exception ex)
        {
            return await Result<KycResponse>.FailAsync(ex.Message);
        }
    }
}
