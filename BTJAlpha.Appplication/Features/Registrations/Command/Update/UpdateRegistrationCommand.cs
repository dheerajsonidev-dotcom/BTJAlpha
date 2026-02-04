using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Registrations;
using BTJAlpha.Domain.Entities.Clients;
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
        private readonly IMapper _mapper;

        public UpdateRegistrationCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<Guid>> Handle(
            UpdateRegistrationCommand req,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1️ Get Registration
                var registration = await _unitOfWork
                    .Repository<TraineeRegistration>()
                    .GetByIdAsync(req.Id);

                if (registration == null || registration.IsDeleted)
                {
                    return await Result<Guid>.FailAsync("Registration not found.");
                }

                // 2️ Map Registration (Address ignored by config)
                _mapper.Map(req, registration);

                // 3️ Update Address via FK (SAFE)
                if (req.Address == null)
                {
                    return await Result<Guid>.FailAsync("Address data is required.");
                }

                var address = await _unitOfWork
                    .Repository<Address>()
                    .GetByIdAsync(registration.AddressId);

                if (address == null)
                {
                    return await Result<Guid>.FailAsync("Address not found.");
                }

                address.Street = req.Address.Street;
                address.Area = req.Address.Area;
                address.City = req.Address.City;
                address.State = req.Address.State;
                address.Country = req.Address.Country;
                address.Pincode = req.Address.Pincode;

                // 4️ Save once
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
