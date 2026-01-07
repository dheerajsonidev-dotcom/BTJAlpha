using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Users;
using BTJAlpha.Application.Responses.Users;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Shared.Wrapper;
using AutoMapper;
using MediatR;

namespace BTJAlpha.Application.Features.Users.Query.GetAll;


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
