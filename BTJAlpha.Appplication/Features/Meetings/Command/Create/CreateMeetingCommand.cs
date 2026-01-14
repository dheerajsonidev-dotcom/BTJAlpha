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

            // ✅ CORRECT EXISTENCE CHECK
            bool exists = await repo.Entities()
                .AnyAsync(x =>
                    x.Title == request.Title &&
                    x.MeetingDate == request.MeetingDate &&
                    x.ClientId == request.ClientId,
                    ct);

            if (exists)
                return Result<Guid>.Fail(
                    $"Meeting '{request.Title}' already exists for this client.");

            // ✅ CORRECT MAPPING
            var meeting = _mapper.Map<Meeting>(request);

            //meeting.Id = Guid.NewGuid();
            //meeting.Status = "Scheduled";

            await repo.AddAsync(meeting);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                meeting.Id,
                "Meeting created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
