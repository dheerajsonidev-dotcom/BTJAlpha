using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Clients.Command.UpdateStatus;

public class UpdateClientStatusCommand
    : UpdateClientStatusRequest, IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
}

public class UpdateClientStatusCommandHandler
    : IRequestHandler<UpdateClientStatusCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateClientStatusCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        UpdateClientStatusCommand request,
        CancellationToken ct)
    {
        var repo = _unitOfWork.Repository<Client>();

        var client = await repo.Entities()
            .FirstOrDefaultAsync(x => x.KycId == request.Id, ct);

        if (client == null)
            return Result<Guid>.Fail("Client not found");

        client.IsActive = request.IsActive;

        await _unitOfWork.SaveAsync(ct);

        return Result<Guid>.Success(
            client.Id,
            request.IsActive
                ? "Client activated successfully"
                : "Client deactivated successfully");
    }
}
