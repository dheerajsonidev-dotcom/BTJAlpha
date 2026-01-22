using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Leads.Commands.Delete
{
    public class DeleteLeadCommand : IRequest<Result<Guid>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteLeadCommandHandler
        : IRequestHandler<DeleteLeadCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLeadCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            DeleteLeadCommand command,
            CancellationToken cancellationToken)
        {
            try
            {
                var lead = await _unitOfWork.Repository<Lead>()
                    .GetByIdAsync(command.Id);

                if (lead == null || lead.IsDeleted)
                {
                    return await Result<Guid>.FailAsync("Lead not found.");
                }

                // Soft delete
                lead.IsDeleted = true;

                //await _unitOfWork.Repository<Lead>().UpdateAsync(lead);
                await _unitOfWork.SaveAsync(cancellationToken);

                return await Result<Guid>.SuccessAsync(
                    lead.Id,
                    "Lead deleted successfully");
            }
            catch (Exception ex)
            {
                return await Result<Guid>.FailAsync(ex.Message);
            }
        }
    }
}
