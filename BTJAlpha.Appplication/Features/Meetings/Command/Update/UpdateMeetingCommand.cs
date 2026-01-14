using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Meeting;
using BTJAlpha.Domain.Entities.Meetings;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Meetings.Command.Update;

public class UpdateMeetingCommand
    : UpdateMeetingRequest, IRequest<Result<Guid>>
{
}

public class UpdateMeetingCommandHandler
    : IRequestHandler<UpdateMeetingCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateMeetingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        UpdateMeetingCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Meeting>();

            // 1. Get existing meeting
            var meeting = await repo.GetByIdAsync(request.Id);
            if (meeting == null)
                return await Result<Guid>.FailAsync("Meeting not found.");

            // 2. Business Logic: Duplicate check
            // Check if another meeting has the same title and date (ignoring milliseconds)
            var startOfHour = new DateTime(request.MeetingDate.Year, request.MeetingDate.Month, request.MeetingDate.Day, request.MeetingDate.Hour, 0, 0);

            bool duplicate = await repo.Entities()
                .AnyAsync(x =>
                    x.Id != request.Id &&
                    x.Title.ToLower() == request.Title.ToLower() &&
                    x.ClientId == request.ClientId &&
                    x.MeetingDate >= startOfHour &&
                    x.MeetingDate < startOfHour.AddHours(1),
                    ct);

            if (duplicate)
                return await Result<Guid>.FailAsync($"Another meeting with title '{request.Title}' already exists around this time.");

            // 3. USE AUTOMAPPER 
            // This copies values from 'request' INTO the existing 'meeting' object
            _mapper.Map(request, meeting);

            // 4. Persistence
             repo.Update(meeting); // Or repo.Update(meeting)
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(meeting.Id, "Meeting updated successfully.");
        }
        catch (Exception ex)
        {
            return await Result<Guid>.FailAsync($"Error: {ex.Message}");
        }
    }
}
