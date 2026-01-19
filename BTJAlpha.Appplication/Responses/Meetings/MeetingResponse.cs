using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Application.Responses.Meetings;

public class MeetingResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateTime MeetingDate { get; set; }
    public string Location { get; set; }
    public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled;

    // Linked Data for the UI Table
    public Guid? ClientId { get; set; }
    public string? ClientName { get; set; }
    public Guid? ProjectId { get; set; }
    public string? ProjectName { get; set; }

    public string? MeetingSummary { get; set; }
    public string? NextSteps { get; set; }
    public bool RequiresFollowUp { get; set; }
    public string Participants { get; set; }
    public DateTime? SuggestedFollowUpDate { get; set; }
    //public string? MeetingLink { get; set; }
    //public string MeetingType { get; set; } 
}
