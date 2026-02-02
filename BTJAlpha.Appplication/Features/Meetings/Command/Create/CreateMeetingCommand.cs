using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Meeting;
using BTJAlpha.Domain.Entities.Meetings;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Meetings.Command.Create;

public class CreateMeetingCommand
    : CreateMeetingRequest, IRequest<Result<Guid>>
{
}

public class CreateMeetingCommandHandler
    : IRequestHandler<CreateMeetingCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateMeetingCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        CreateMeetingCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Meeting>();

            // 1. IMPROVED EXISTENCE CHECK
            // Check if a meeting with the same title exists on the same day for this client
            var startOfDay = request.MeetingDate.Date;
            var endOfDay = startOfDay.AddDays(1);

            bool exists = await repo.Entities().AnyAsync(x =>
                x.Title.ToLower() == request.Title.ToLower() &&
                x.MeetingDate >= startOfDay &&
                x.MeetingDate < endOfDay &&
                x.ClientId == request.ClientId,
                ct);

            if (exists)
                return await Result<Guid>.FailAsync(
                    $"A meeting with the title '{request.Title}' is already scheduled for this date.");

            // 2. MAPPING
            // If AutoMapper is configured, use it. Otherwise, map manually to ensure accuracy.
            var meeting = new Meeting
            {
                Title = request.Title,
                MeetingDate = request.MeetingDate,
                Location = request.Location,
                ClientId = request.ClientId,
                ProjectId = request.ProjectId,
                MeetingSummary = request.MeetingSummary,
                NextSteps = request.NextSteps,
                Status = request.Status,
                RequiresFollowUp = request.RequiresFollowUp,
                SuggestedFollowUpDate = request.SuggestedFollowUpDate,
                Participants = request.Participants
            };

            // 3. PERSISTENCE
            await repo.AddAsync(meeting, ct);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(
                meeting.Id,
                "Meeting scheduled successfully.");
        }
        catch (Exception ex)
        {
            // Log exception here (e.g., _logger.LogError)
            return await Result<Guid>.FailAsync($"Error creating meeting: {ex.Message}");
        }
    }
}
