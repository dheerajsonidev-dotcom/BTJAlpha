using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Leads;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Leads.Commands.Update
{
    public class UpdateLeadCommand : UpdateLeadRequest, IRequest<Result<Guid>>
    {
        //public Guid Id { get; set; }
        //public UpdateLeadRequest Request { get; set; }
    }

    public class UpdateLeadCommandHandler
        : IRequestHandler<UpdateLeadCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLeadCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            UpdateLeadCommand req,
            CancellationToken cancellationToken)
        {
            try
            {
                var lead = await _unitOfWork.Repository<Lead>()
                    .GetByIdAsync(req.Id);

                if (lead == null || lead.IsDeleted)
                {
                    return await Result<Guid>.FailAsync("Lead not found.");
                }

                //var req = command.Request;

                lead.ContactName = req.ContactName;
                lead.CompanyName = req.CompanyName;
                lead.Email = req.Email;
                lead.PhoneNumber = req.PhoneNumber;
                lead.Source = req.Source;
                lead.Requirements = req.Requirements;
                lead.EstimatedValue = req.EstimatedValue;
                lead.Status = req.Status;

                //await _unitOfWork.Repository<Lead>().UpdateAsync(lead);
                await _unitOfWork.SaveAsync(cancellationToken);

                return await Result<Guid>.SuccessAsync(
                    lead.Id,
                    "Lead updated successfully");
            }
            catch (Exception ex)
            {
                return await Result<Guid>.FailAsync(ex.Message);
            }
        }
    }
}
