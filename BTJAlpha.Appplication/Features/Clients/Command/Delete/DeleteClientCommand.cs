using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Clients.Command.Delete;

public class DeleteClientCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
}

public class DeleteClientCommandHandler
    : IRequestHandler<DeleteClientCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteClientCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        DeleteClientCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Client>();
            var client = await repo.GetByIdAsync(request.Id);

            if (client == null)
                return Result<Guid>.Fail("Client not found.");

            repo.Delete(client);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                client.Id,
                "Client deleted successfully.");
        }
        catch (Exception ex)
        {
            // keep this during development
            return Result<Guid>.Fail(
                ex.InnerException?.Message ?? ex.Message);
        }
    }
}
