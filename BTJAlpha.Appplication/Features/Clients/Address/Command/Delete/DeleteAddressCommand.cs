using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Clients.Addresses.Command.Delete;

public class DeleteAddressCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
}

public class DeleteAddressCommandHandler
    : IRequestHandler<DeleteAddressCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAddressCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        DeleteAddressCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Address>();
            var address = await repo.GetByIdAsync(request.Id);

            if (address == null)
                return Result<Guid>.Fail("Address not found.");

            repo.Delete(address);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                address.Id,
                "Address deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
