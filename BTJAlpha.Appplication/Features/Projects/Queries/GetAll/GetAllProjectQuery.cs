using AutoMapper;
using BTJAAlpha.Application.Responses.Project;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Projects.Queries.GetAll;

public class GetProjectQuery
    : PagedRequest, IRequest<Result<PaginatedResult<ProjectResponse>>>
{
    public Guid? ClientId { get;set; }
}

public class GetAllProjectQueryHandler
    : IRequestHandler<GetProjectQuery, Result<PaginatedResult<ProjectResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllProjectQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<ProjectResponse>>> Handle(
        GetProjectQuery request,
        CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<Project>()
           .Entities()
           .Include(x => x.Client)
           .AsNoTracking()
           .AsQueryable();

            if(request.ClientId.HasValue && request.ClientId != Guid.Empty)
            {
                query = query.Where(x => x.ClientId == request.ClientId);
            }

            // Search Logic
            if (!string.IsNullOrWhiteSpace(request.StringSearch))
            {
                var search = request.StringSearch.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(search) ||
                                         x.Client.Name.ToLower().Contains(search));
            }

            query = query.OrderByDescending(x => x.StartDate);

            var queryResult = await query
             .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var result = _mapper.Map<PaginatedResult<ProjectResponse>>(queryResult);

            return Result<PaginatedResult<ProjectResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<ProjectResponse>>.Fail(ex.Message);
        }
    }
}
