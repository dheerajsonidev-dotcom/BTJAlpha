using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using System.Net;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.Clients.Addresses.Command.Delete;

public class DeleteAddressCommand : IRequest<Result<int>>
{
    public int Id { get; set; }

    public DeleteAddressCommand(int id)
    {
        Id = id;
    }
}

public class DeleteAddressCommandHandler
    : IRequestHandler<DeleteAddressCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAddressCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        DeleteAddressCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Address>();
            var address = await repo.GetByIdAsync(request.Id);

            if (address == null)
                return Result<int>.Fail("Address not found.");

            repo.Delete(address);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                address.Id,
                "Address deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
