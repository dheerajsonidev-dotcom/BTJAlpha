using AutoMapper;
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
    private readonly IMapper _mapper;

    public UpdateClientCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        UpdateClientCommand request,
        CancellationToken ct)
    {
        try
        {
            // 1. Fetch Client including Addresses
            var repo = _unitOfWork.Repository<Client>();
            var client = await repo.Entities()
                .Include(x => x.Addresses)
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (client == null)
                return await Result<Guid>.FailAsync("Client not found.");

            // 2. Duplicate Email Check (Case-Insensitive & Excluding Current)
            bool duplicateExists = await repo.Entities()
                .AnyAsync(x => x.Email.ToLower() == request.Email.ToLower() && x.Id != request.Id, ct);

            if (duplicateExists)
                return await Result<Guid>.FailAsync($"Another client with email '{request.Email}' already exists.");

            // 3. Map top-level properties (Name, Email, Phone, Company)
            _mapper.Map(request, client);

            // 4. Manual Address Collection Syncing
            // A. Remove addresses not present in the request
            var requestAddressIds = request.Addresses.Where(a => a.Id.HasValue).Select(a => a.Id!.Value).ToList();
            var addressesToRemove = client.Addresses.Where(a => !requestAddressIds.Contains(a.Id)).ToList();
          
            foreach (var addr in addressesToRemove)
            {
                client.Addresses.Remove(addr);
            }

            // B. Update or Add Addresses
            foreach (var addressReq in request.Addresses)
            {
                if (addressReq.Id.HasValue && addressReq.Id != Guid.Empty)
                {
                    // Update existing
                    var existingAddress = client.Addresses.FirstOrDefault(a => a.Id == addressReq.Id);
                    if (existingAddress != null)
                    {
                        _mapper.Map(addressReq, existingAddress);
                    }
                }
                else
                {
                    // Add new
                    var newAddress = _mapper.Map<Address>(addressReq);
                    newAddress.Id = Guid.NewGuid();
                    newAddress.ClientId = client.Id;
                    client.Addresses.Add(newAddress);
                }
            }

            // 5. Persistence
             repo.Update(client);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(client.Id, "Client and address details updated successfully.");
        }
        catch (Exception ex)
        {
            return await Result<Guid>.FailAsync(ex.InnerException?.Message ?? ex.Message);
        }
    }
}
