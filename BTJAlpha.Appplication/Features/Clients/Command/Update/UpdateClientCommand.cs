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
            var repo = _unitOfWork.Repository<Client>();

            // With OwnsOne, Address is automatically included
            var client = await repo.Entities()
            .Include(x => x.Address)
            .Include(x => x.Kyc)
                .ThenInclude(k => k.Bank)
            .FirstOrDefaultAsync(x => x.Id == request.Id);
            if (client == null) return await Result<Guid>.FailAsync("Client not found.");

            // Update main properties and the nested Address object
            _mapper.Map(request, client);

             repo.Update(client);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(client.Id, "Client details updated.");
        }
        catch (Exception ex)
        {
            return await Result<Guid>.FailAsync(ex.InnerException?.Message ?? ex.Message);
        }
    }
}
