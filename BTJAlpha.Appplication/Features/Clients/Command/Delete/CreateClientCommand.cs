using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Appplication.Features.Client.Command.Delete;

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

            // 1️⃣ Logic Check – Prevent duplicate client by Email
            bool exists = await repo.Entities()
                .AnyAsync(x => x.Email == request.Email, ct);

            if (exists)
            {
                return Result<Guid>.Fail(
                    $"Client with email '{request.Email}' already exists.");
            }

            // 2️⃣ Map Request → Entity
            var client = _mapper.Map<Client>(request);

            // 3️⃣ Generate UID
            client.Uid = Guid.NewGuid();

            // 4️⃣ Save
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
