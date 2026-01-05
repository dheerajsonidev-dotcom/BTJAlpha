using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Users;
using Zenvy.Application.Responses.Users;
using Zenvy.Domain.Entities.Identity;
using Zenvy.Shared.Wrapper;
using AutoMapper;
using MediatR;

namespace Zenvy.Application.Features.Users.Query.GetById;

public class GetByIdQuery: IRequest<Result<UserResponse>>
{
    public Guid Id { get; set; }
}


public class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, Result<UserResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<UserResponse>> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {

            var user = _unitOfWork.Repository<ApplicationUser>().Entities().FirstOrDefault(x=>x.Id == request.Id);

            if(user == null)
            {
                return Result<UserResponse>.Fail("User Not found");
            }
       

            var applicationUser = _mapper.Map<UserResponse>(user);

            return Result<UserResponse>.Success(applicationUser);
        }
        catch (Exception ex)
        {
            return Result<UserResponse>.Fail(ex.Message);
        }
    }
}
