using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Registrations;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Registrations;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Registrations.Commands.Create
{
    public class CreateRegistrationCommand
        : CreateTraineeRegistrationRequest, IRequest<Result<Guid>>
    {
    }

    public class CreateRegistrationCommandHandler
        : IRequestHandler<CreateRegistrationCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRegistrationCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateRegistrationCommand req,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1️ Create Address
                var address = new Address
                {
                    Street = req.Address.Street,
                    Area = req.Address.Area,
                    City = req.Address.City,
                    State = req.Address.State,
                    Country = req.Address.Country,
                    Pincode = req.Address.Pincode
                };

                await _unitOfWork.Repository<Address>().AddAsync(address,cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);

                // 2️ Create Registration
                var registration = new TraineeRegistration
                {
                    StudentName = req.StudentName,
                    CollegeName = req.CollegeName,
                    Stream = req.Stream,
                    Course = req.Course,
                    Notes = req.Notes,
                    PassingYear = req.PassingYear,
                    TotalFee = req.TotalFee,
                    PaidFee = req.PaidFee,
                    AddressId = address.Id
                };

                await _unitOfWork.Repository<TraineeRegistration>()
                    .AddAsync(registration,cancellationToken);

                await _unitOfWork.SaveAsync(cancellationToken);

                return await Result<Guid>.SuccessAsync(
                    registration.Id,
                    "Student registered successfully");
            }
            catch (Exception ex)
            {
                return await Result<Guid>.FailAsync(ex.Message);
            }
        }
    }
}
