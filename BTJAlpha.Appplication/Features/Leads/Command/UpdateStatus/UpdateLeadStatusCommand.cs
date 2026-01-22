using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Domain.Enums;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Leads.Commands.UpdateStatus
{
    public class UpdateLeadStatusCommand : IRequest<Result<Guid>>
    {
        public Guid Id { get; set; }
        public LeadStatus Status { get; set; }
    }

    public class UpdateLeadStatusCommandHandler
        : IRequestHandler<UpdateLeadStatusCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLeadStatusCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            UpdateLeadStatusCommand command,
            CancellationToken cancellationToken)
        {
            try
            {
                var lead = await _unitOfWork.Repository<Lead>()
                    .GetByIdAsync(command.Id);

                if (lead == null || lead.IsDeleted)
                {
                    return await Result<Guid>
                        .FailAsync("Lead not found.");
                }

                lead.Status = command.Status;

                await _unitOfWork.SaveAsync(cancellationToken);

                return await Result<Guid>.SuccessAsync(
                    lead.Id,
                    $"Lead status updated to {command.Status}.");
            }
            catch (Exception ex)
            {
                return await Result<Guid>.FailAsync(ex.Message);
            }
        }
    }
}
