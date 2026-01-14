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
                .AsQueryable();

            // 🔹 Optional search by Title
            if (!string.IsNullOrEmpty(request.StringSearch))
            {
                query = query.Where(x =>
                    x.Title.Contains(request.StringSearch));
            }

            query = query.OrderBy(x => x.MeetingDate);

            // 🔹 Paginate
            var queryResult = await query
                  .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            // 🔹 Map to Response DTO
            var result = _mapper.Map<PaginatedResult<MeetingResponse>>(queryResult);

            return Result<PaginatedResult<MeetingResponse>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<PaginatedResult<MeetingResponse>>.Fail(ex.Message);
        }
    }
}
