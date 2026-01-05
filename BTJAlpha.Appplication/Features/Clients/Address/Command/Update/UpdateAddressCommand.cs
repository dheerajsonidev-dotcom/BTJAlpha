using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using System.Net;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.Clients.Addresses.Command.Update;

public class UpdateAddressCommand
    : UpdateAddressRequest, IRequest<Result<int>>
{
}

public class UpdateAddressCommandHandler
    : IRequestHandler<UpdateAddressCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAddressCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        UpdateAddressCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Address>();
            var address = await repo.GetByIdAsync(request.Id);

            if (address == null)
                return Result<int>.Fail("Address not found.");

            address.ClientId = request.ClientId;
            address.Street = request.Street;
            address.Area = request.Area;
            address.City = request.City;
            address.State = request.State;
            address.Country = request.Country;
            address.Pincode = request.Pincode;
            address.IsActive = request.IsActive;

            repo.Update(address);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                address.Id,
                "Address updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
