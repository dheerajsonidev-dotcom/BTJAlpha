using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Leads;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Domain.Enums;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Leads.Queries.GetAll
{
    public class GetAllLeadsQuery
        : PagedRequest, IRequest<Result<PaginatedResult<LeadResponse>>>
    {
        public string? Search { get; set; }          // 🔍 Text Search
        public LeadStatus? Status { get; set; }      // 🎯 Status Filter
    }

    public class GetAllLeadsQueryHandler
        : IRequestHandler<GetAllLeadsQuery, Result<PaginatedResult<LeadResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllLeadsQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<PaginatedResult<LeadResponse>>> Handle(
            GetAllLeadsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var leadsQuery = _unitOfWork.Repository<Lead>()
                    .Entities()
                    .Where(x => !x.IsDeleted);

                // ===============================
                // 🔍 SEARCH QUERY
                // ===============================
                if (!string.IsNullOrWhiteSpace(request.Search))
                {
                    var search = request.Search.ToLower();

                    leadsQuery = leadsQuery.Where(x =>
                        x.ContactName.ToLower().Contains(search) ||
                        x.CompanyName.ToLower().Contains(search) ||
                        x.Email.ToLower().Contains(search) ||
                        x.PhoneNumber.ToLower().Contains(search));
                }

                // ===============================
                // 🎯 STATUS FILTER
                // ===============================
                if (request.Status.HasValue)
                {
                    leadsQuery = leadsQuery
                        .Where(x => x.Status == request.Status.Value);
                }

                leadsQuery = leadsQuery
                    .OrderByDescending(x => x.CreatedOn);

                var pagedLeads = await leadsQuery
                    .ToPaginatedListAsync(
                        request.PageNumber,
                        request.PageSize);

                var result = _mapper
                    .Map<PaginatedResult<LeadResponse>>(pagedLeads);

                return Result<PaginatedResult<LeadResponse>>
                    .Success(result);
            }
            catch (Exception ex)
            {
                return Result<PaginatedResult<LeadResponse>>
                    .Fail(ex.Message);
            }
        }
    }
}
