using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Clients.Addresses.Command.Update;

public class UpdateAddressCommand
    : UpdateAddressRequest, IRequest<Result<Guid>>
{
}

public class UpdateAddressCommandHandler
    : IRequestHandler<UpdateAddressCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAddressCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        UpdateAddressCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Address>();
            var address = await repo.GetByIdAsync(request.Id);

            if (address == null)
                return Result<Guid>.Fail("Address not found.");

            //address.ClientId = request.ClientId;
            address.Street = request.Street;
            address.Area = request.Area;
            address.City = request.City;
            address.State = request.State;
            address.Country = request.Country;
            address.Pincode = request.Pincode;
            repo.Update(address);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                address.Id,
                "Address updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
