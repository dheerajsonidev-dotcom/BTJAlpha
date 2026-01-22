using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Responses.Leads;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Leads.Queries.GetAll
{
    public class GetAllLeadsQuery : IRequest<Result<List<LeadResponse>>> { }

    public class GetAllLeadsQueryHandler
        : IRequestHandler<GetAllLeadsQuery, Result<List<LeadResponse>>>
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

        public async Task<Result<List<LeadResponse>>> Handle(
            GetAllLeadsQuery query,
            CancellationToken cancellationToken)
        {
            var leads = await _unitOfWork
                .Repository<Lead>()
                .Entities(false)
                .Where(x => !x.IsDeleted)
                .ToListAsync(cancellationToken);

            var data = _mapper.Map<List<LeadResponse>>(leads);

            return await Result<List<LeadResponse>>.SuccessAsync(
                data,
                "Leads fetched successfully");
        }
    }
}
