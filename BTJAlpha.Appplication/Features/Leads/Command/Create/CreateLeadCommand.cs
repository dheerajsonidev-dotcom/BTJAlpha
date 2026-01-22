using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Leads;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Domain.Enums;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Leads.Commands.Create
{
    public class CreateLeadCommand : CreateLeadRequest, IRequest<Result<Guid>>
    {
        //public CreateLeadRequest Request { get; set; }
    }

    public class CreateLeadCommandHandler
        : IRequestHandler<CreateLeadCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLeadCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateLeadCommand req,
            CancellationToken cancellationToken)
        {
            try
            {
                //var req = command.Request;

                var lead = new Lead
                {
                    ContactName = req.ContactName,
                    CompanyName = req.CompanyName,
                    Email = req.Email,
                    PhoneNumber = req.PhoneNumber,
                    Source = req.Source,
                    Requirements = req.Requirements,
                    EstimatedValue = req.EstimatedValue,
                    Status = LeadStatus.New
                };

                await _unitOfWork.Repository<Lead>().AddAsync(lead);
                await _unitOfWork.SaveAsync(cancellationToken);

                return await Result<Guid>.SuccessAsync(
                    lead.Id,
                    "Lead created successfully");
            }
            catch (Exception ex)
            {
                return await Result<Guid>.FailAsync(ex.Message);
            }
        }
    }
}
