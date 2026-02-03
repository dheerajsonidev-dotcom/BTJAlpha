using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Registrations;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Registrations.Commands.Delete
{
    public class DeleteRegistrationCommand : IRequest<Result<Guid>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteRegistrationCommandHandler
        : IRequestHandler<DeleteRegistrationCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRegistrationCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            DeleteRegistrationCommand req,
            CancellationToken cancellationToken)
        {
            try
            {
                var registration = await _unitOfWork
                    .Repository<TraineeRegistration>()
                    .GetByIdAsync(req.Id);

                if (registration == null || registration.IsDeleted)
                {
                    return await Result<Guid>.FailAsync("Registration not found.");
                }

                registration.IsDeleted = true;

                await _unitOfWork.SaveAsync(cancellationToken);

                return await Result<Guid>.SuccessAsync(
                    registration.Id,
                    "Registration deleted successfully");
            }
            catch (Exception ex)
            {
                return await Result<Guid>.FailAsync(ex.Message);
            }
        }
    }
}
