using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Registrations;
using BTJAlpha.Domain.Entities.Registrations;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Registrations.Commands.Update
{
    public class UpdateRegistrationCommand
        : UpdateTraineeRegistrationRequest, IRequest<Result<Guid>>
    {
    }

    public class UpdateRegistrationCommandHandler
        : IRequestHandler<UpdateRegistrationCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRegistrationCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            UpdateRegistrationCommand req,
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

                // 1️ Update Registration
                registration.StudentName = req.StudentName;
                registration.CollegeName = req.CollegeName;
                registration.Stream = req.Stream;
                registration.Course = req.Course;
                registration.Notes = req.Notes;
                registration.PassingYear = req.PassingYear;
                registration.TotalFee = req.TotalFee;
                registration.PaidFee = req.PaidFee;

                // 2️ Update Address
                registration.Address.Street = req.Address.Street;
                registration.Address.Area = req.Address.Area;
                registration.Address.City = req.Address.City;
                registration.Address.State = req.Address.State;
                registration.Address.Country = req.Address.Country;
                registration.Address.Pincode = req.Address.Pincode;

                await _unitOfWork.SaveAsync(cancellationToken);

                return await Result<Guid>.SuccessAsync(
                    registration.Id,
                    "Registration updated successfully");
            }
            catch (Exception ex)
            {
                return await Result<Guid>.FailAsync(ex.Message);
            }
        }
    }
}
