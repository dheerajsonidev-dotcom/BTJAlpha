using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Responses.Leads;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Leads.Queries.GetById
{
    public class GetLeadByIdQuery : IRequest<Result<LeadResponse>>
    {
        public Guid Id { get; set; }
    }

    public class GetLeadByIdQueryHandler
        : IRequestHandler<GetLeadByIdQuery, Result<LeadResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetLeadByIdQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<LeadResponse>> Handle(
            GetLeadByIdQuery query,
            CancellationToken cancellationToken)
        {
            var lead = await _unitOfWork
                .Repository<Lead>()
                .Entities(false)
                .FirstOrDefaultAsync(
                    x => x.Id == query.Id && !x.IsDeleted,
                    cancellationToken);

            if (lead == null)
                return await Result<LeadResponse>.FailAsync("Lead not found");

            var data = _mapper.Map<LeadResponse>(lead);

            return await Result<LeadResponse>.SuccessAsync(
                data,
                "Lead fetched successfully");
        }
    }
}
