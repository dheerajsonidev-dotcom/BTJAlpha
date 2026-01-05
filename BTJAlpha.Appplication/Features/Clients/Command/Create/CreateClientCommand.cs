using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Appplication.Features.Client.Command.Create;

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

            // 1. Logic Check: Does it exist?
            // Using Email as unique identifier for Client
            bool exists = await repo.Entities()
                .AnyAsync(x => x.Email == request.Email, ct);

            if (exists)
            {
                return Result<Guid>.Fail(
                    $"Client with email '{request.Email}' already exists.");
            }

            var client = _mapper.Map<Client>(request);

            // Ensure UID is generated
            client.Uid = Guid.NewGuid();

            await repo.AddAsync(client);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                client.Uid,
                "Client created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
