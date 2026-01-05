using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Appplication.Features.Client.Command.Update;

public class UpdateClientCommand : UpdateClientRequest, IRequest<Result<int>>
{
}

public class UpdateClientCommandHandler
    : IRequestHandler<UpdateClientCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateClientCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        UpdateClientCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Client>();
            var client = await repo.GetByIdAsync(request.Id);

            if (client == null)
                return Result<int>.Fail("Client not found.");

            // 1️⃣ Check for duplicate Email (excluding current client)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(
                    x => x.Email == request.Email && x.Id != request.Id,
                    ct);

            if (duplicateExists)
            {
                return Result<int>.Fail(
                    $"Another client with email '{request.Email}' already exists.");
            }

            // 2️⃣ Update fields
            client.Name = request.Name;
            client.Company = request.Company;
            client.PhoneNo = request.PhoneNo;
            client.Email = request.Email;
            client.IsActive = request.IsActive;

            repo.Update(client);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                client.Id,
                "Client updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
