using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Application.Requests.Meeting;

public class UpdateMeetingRequest
{
    public Guid Id { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? ClientId { get; set; }

    public string Title { get; set; } = null!;
    public string? MeetingSummary { get; set; } // Matches Entity
    public string? NextSteps { get; set; }      // Matches Entity
    //public string MeetingType { get; set; } = "Client";
    public MeetingStatus Status { get; set; }   // Use Enum for safety
    public DateTime MeetingDate { get; set; }

    public string? Location { get; set; }
    //public string? MeetingLink { get; set; }

    public bool RequiresFollowUp { get; set; }   // Matches Entity
    public DateTime? SuggestedFollowUpDate { get; set; } // Matches Entity

    public string Participants { get; set; } = null!;
}