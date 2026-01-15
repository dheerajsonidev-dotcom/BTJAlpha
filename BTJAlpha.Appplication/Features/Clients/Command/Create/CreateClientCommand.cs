using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Appplication.Features.Clients.Command.Create;

public class CreateClientCommand : CreateClientRequest, IRequest<Result<Guid>>
{
}

public class CreateClientCommandHandler
    : IRequestHandler<CreateClientCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateClientCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
    CreateClientCommand request,
    CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Client>();

            // 1. Check if email exists
            bool exists = await repo.Entities()
                .AnyAsync(x => x.Email.ToLower() == request.Email.ToLower(), ct);

            if (exists)
                return await Result<Guid>.FailAsync($"Email '{request.Email}' is already registered.");

            // 2. Map Client and Address
            // AutoMapper will automatically map request.Address to client.Address 
            // if your Profile is set up correctly.
            var client = _mapper.Map<Client>(request);

            client.Id = Guid.NewGuid();
            client.IsActive = true;

            // 3. Persistence
            await repo.AddAsync(client);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(client.Id, "Client onboarded successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(
                ex.InnerException?.Message ?? ex.Message);
        }
    }
}