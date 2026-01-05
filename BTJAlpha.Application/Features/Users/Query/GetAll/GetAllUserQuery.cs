using Zenvy.Application.Extensions;
using Zenvy.Application.Interfaces.Persistence;
using Zenvy.Application.Requests.Users;
using Zenvy.Application.Responses.Users;
using Zenvy.Domain.Entities.Identity;
using Zenvy.Shared.Wrapper;
using AutoMapper;
using MediatR;

namespace Zenvy.Application.Features.Users.Query.GetAll;


public class GetAllUserQuery : UserPagingRequest, IRequest<Result<PaginatedResult<UserResponse>>>
{
}

public class GetAllUserQueryHandler : IRequestHandler<GetAllUserQuery, Result<PaginatedResult<UserResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllUserQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<UserResponse>>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
    {
        try
        {

            IQueryable<ApplicationUser> query = _unitOfWork.Repository<ApplicationUser>().Entities();

            if (!string.IsNullOrEmpty(request.SortColumn))
            {
                query = query.ApplySorting(request.SortColumn, request.SortOrder);
            }

            var assetsQuery = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var assets = _mapper.Map<PaginatedResult<UserResponse>>(assetsQuery);

            return Result<PaginatedResult<UserResponse>>.Success(assets);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<UserResponse>>.Fail(ex.Message);
        }
    }
}
