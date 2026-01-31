using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Kyc.Bank;
using BTJAlpha.Domain.Entities.KYC;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.KYC.Bank.Queries.GetAll;

public class GetAllBankQuery
    : PagedRequest, IRequest<Result<PaginatedResult<BankResponse>>>
{
    public Guid KycId { get; set; }
}

public class GetAllBankQueryHandler
    : IRequestHandler<GetAllBankQuery, Result<PaginatedResult<BankResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllBankQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<BankResponse>>> Handle(
        GetAllBankQuery request,
        CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<BTJAlpha.Domain.Entities.KYC.Bank>()
                .Entities()
                .Where(x => x.KycId == request.KycId)
                .OrderByDescending(x => x.CreatedOn);

            var queryResult = await query
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var result = _mapper.Map<PaginatedResult<BankResponse>>(queryResult);

            return Result<PaginatedResult<BankResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<BankResponse>>.Fail(ex.Message);
        }
    }
}
