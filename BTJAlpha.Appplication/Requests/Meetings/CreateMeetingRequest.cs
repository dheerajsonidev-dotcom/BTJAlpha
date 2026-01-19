using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Application.Requests.Meeting;

public class CreateMeetingRequest
{
    public Guid? ProjectId { get; set; }
    public Guid? ClientId { get; set; }
    public string Title { get; set; } = null!;
    public string? MeetingSummary { get; set; } // Renamed from Description/Notes to match Entity
    public string? NextSteps { get; set; }     // Added for post-meeting actions
    //public string MeetingType { get; set; } = "Client";
    public DateTime MeetingDate { get; set; }
    public string? Location { get; set; }
    //public string? MeetingLink { get; set; }
    public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled; // Use Enum
    public bool RequiresFollowUp { get; set; }
    public DateTime? SuggestedFollowUpDate { get; set; }
    public string Participants { get; set; } = string.Empty;
}