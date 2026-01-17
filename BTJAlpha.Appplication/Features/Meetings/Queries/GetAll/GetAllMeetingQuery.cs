using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Meetings;
using BTJAlpha.Domain.Entities.Meetings;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Meetings.Queries.GetAll;

public class GetAllMeetingsQuery
    : PagedRequest, IRequest<Result<PaginatedResult<MeetingResponse>>>
{
    public Guid? ClientId { get; set; }
    public Guid? ProjectId { get; set; }
    public string? Status { get; set; }
}

public class GetAllMeetingsQueryHandler
    : IRequestHandler<GetAllMeetingsQuery, Result<PaginatedResult<MeetingResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllMeetingsQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<MeetingResponse>>> Handle(
        GetAllMeetingsQuery request,
        CancellationToken ct)
    {
        try
        {
            var query = _unitOfWork.Repository<Meeting>()
                .Entities()
                .Include(x => x.Client)   // Essential for IT Agency context
                .Include(x => x.Project)  // Essential for IT Agency context
                .AsNoTracking()           // Performance: Read-only query
                .AsQueryable();

            // 1. FILTER: Search by Title, Client Name, or Location
            if (!string.IsNullOrWhiteSpace(request.StringSearch))
            {
                var search = request.StringSearch.ToLower();
                query = query.Where(x =>
                    x.Title.ToLower().Contains(search) ||
                    x.Location.ToLower().Contains(search) ||
                    (x.Client != null && x.Client.Name.ToLower().Contains(search)) ||
                    (x.Project != null && x.Project.Name.ToLower().Contains(search)));
            }

            // 2. FILTER: Specific Client or Status
            if (request.ClientId.HasValue && request.ClientId != Guid.Empty)
                query = query.Where(x => x.ClientId == request.ClientId);

            if (request.ProjectId.HasValue && request.ProjectId != Guid.Empty)
                query = query.Where(x => x.ProjectId == request.ProjectId);

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(x => x.Status.ToString() == request.Status);

            // 3. SORT: Most recent meetings first
            query = query.OrderByDescending(x => x.MeetingDate);

            // 4. PAGINATE & MAP
            // Note: Mapping here uses the ProjectTo or manual mapping after pagination

            var paginatedResult = await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
            var paginatedList = _mapper.Map<PaginatedResult<MeetingResponse>>(paginatedResult);
  
            return await Result<PaginatedResult<MeetingResponse>>.SuccessAsync(paginatedList);
        }
        catch (Exception ex)
        {
            return await Result<PaginatedResult<MeetingResponse>>.FailAsync(ex.Message);
        }
    }
}
