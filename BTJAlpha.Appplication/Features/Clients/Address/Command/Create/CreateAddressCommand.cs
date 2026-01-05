using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Domain.Entities.Client;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using System.Net;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.Clients.Addresses.Command.Create;

public class CreateAddressCommand
    : CreateAddressRequest, IRequest<Result<Guid>>
{
}

public class CreateAddressCommandHandler
    : IRequestHandler<CreateAddressCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateAddressCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        CreateAddressCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Address>();

            var address = _mapper.Map<Address>(request);
            address.Uid = Guid.NewGuid();

            await repo.AddAsync(address);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                address.Uid,
                "Address created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
