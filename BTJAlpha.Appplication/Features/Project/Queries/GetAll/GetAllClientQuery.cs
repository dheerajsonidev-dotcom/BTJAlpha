using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Projects;
using BTJAlpha.Domain.Entities.Project;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Products;

namespace BTJAlpha.Application.Features.Projects.Queries.GetAll;

public class GetAllProjectQuery
    : PagedRequest, IRequest<Result<PaginatedResult<ProjectResponse>>>
{
}

public class GetAllProjectQueryHandler
    : IRequestHandler<GetAllProjectQuery, Result<PaginatedResult<ProjectResponse>>>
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
        GetAllProjectQuery request,
        CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<Project>()
                .Entities()
                .AsQueryable();

            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x =>
                    x.Name.Contains(request.StringSearch));
            }

            query = query.OrderBy(x => x.Name);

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
