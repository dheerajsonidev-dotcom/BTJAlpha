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

    public UpdateMeetingCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        UpdateMeetingCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Meeting>();

            // 🔹 Get existing meeting
            var meeting = await repo.GetByIdAsync(request.Id);
            if (meeting == null)
                return Result<Guid>.Fail("Meeting not found.");

            // 🔹 Duplicate check (business rule)
            bool duplicate = await repo.Entities()
                .AnyAsync(x =>
                    x.Id != request.Id &&
                    x.Title == request.Title &&
                    x.MeetingDate == request.MeetingDate &&
                    x.ClientId == request.ClientId,
                    ct);

            if (duplicate)
                return Result<Guid>.Fail(
                    $"Another meeting with title '{request.Title}' already exists.");

            // 🔹 Update fields (MATCH ENTITY)
            meeting.ProjectId = request.ProjectId;
            meeting.ClientId = request.ClientId;

            meeting.Title = request.Title;
            meeting.Description = request.Description;
            meeting.MeetingType = request.MeetingType;
            meeting.MeetingDate = request.MeetingDate;

            meeting.Location = request.Location;
            meeting.MeetingLink = request.MeetingLink;

            meeting.Status = request.Status;

            meeting.Notes = request.Notes;
            meeting.IsFollowUpRequired = request.IsFollowUpRequired;
            meeting.FollowUpDate = request.FollowUpDate;

            meeting.Participants = request.Participants;

            // 🔹 Save
            repo.Update(meeting);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                meeting.Id,
                "Meeting updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
