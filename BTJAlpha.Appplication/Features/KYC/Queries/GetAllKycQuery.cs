using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Kyc;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.KYC;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Kyc.Queries.GetAll;

public class GetAllKycQuery
    : PagedRequest, IRequest<Result<PaginatedResult<KycResponse>>>
{
    // optional search later
}

public class GetAllKycQueryHandler
    : IRequestHandler<GetAllKycQuery, Result<PaginatedResult<KycResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllKycQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<KycResponse>>> Handle(
        GetAllKycQuery request,
        CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<BTJAlpha.Domain.Entities.KYC.KYC>()
                .Entities()
                .Include(x => x.Client)
                .Include(x => x.Bank)
                .AsNoTracking()
                .AsQueryable();

            // 🔍 Search (Client Name / Company / CIN)
            if (!string.IsNullOrWhiteSpace(request.StringSearch))
            {
                var search = request.StringSearch.ToLower().Trim();
                query = query.Where(x =>
                    x.CinNumber.ToLower().Contains(search) ||
                    x.Client.Name.ToLower().Contains(search) ||
                    x.Client.Company.ToLower().Contains(search));
            }

            query = query.OrderByDescending(x => x.CreatedOn);

            var queryResult = await query
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var result = _mapper
                .Map<PaginatedResult<KycResponse>>(queryResult);

            return await Result<PaginatedResult<KycResponse>>.SuccessAsync(result);
        }
        catch (Exception ex)
        {
            return await Result<PaginatedResult<KycResponse>>
                .FailAsync($"Failed to retrieve KYC records: {ex.Message}");
        }
    }
}
