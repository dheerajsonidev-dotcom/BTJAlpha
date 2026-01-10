using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Appplication.Features.Clients.Command.Update;

public class UpdateClientCommand : UpdateClientRequest, IRequest<Result<Guid>>
{
}

public class UpdateClientCommandHandler
    : IRequestHandler<UpdateClientCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateClientCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        UpdateClientCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Client>();
            var client = await repo.GetByIdAsync(request.Id);

            if (client == null)
                return Result<Guid>.Fail("Client not found.");

            // 1️⃣ Check for duplicate Email (excluding current client)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(
                    x => x.Email == request.Email && x.Id != request.Id,
                    ct);

            if (duplicateExists)
            {
                return Result<Guid>.Fail(
                    $"Another client with email '{request.Email}' already exists.");
            }

            // 2️⃣ Update fields
            client.Name = request.Name;
            client.Company = request.Company;
            client.PhoneNumber = request.PhoneNumber;
            client.Email = request.Email;
            repo.Update(client);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                client.Id,
                "Client updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
