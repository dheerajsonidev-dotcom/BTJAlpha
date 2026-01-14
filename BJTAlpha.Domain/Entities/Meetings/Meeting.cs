using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Domain.Enums;


namespace BTJAlpha.Domain.Entities.Meetings;

public class Meeting : FullAuditableEntity<Guid>
{
    public string Title { get; set; } = null!;
    public DateTime MeetingDate { get; set; }
    public string? Location { get; set; } // Physical address or Office Room

    // Links
    public Guid? ClientId { get; set; }
    public virtual Client? Client { get; set; }
    public Guid? ProjectId { get; set; }
    public virtual Project? Project { get; set; }

    // Meeting Content (The "History" Details)
    public string? MeetingSummary { get; set; } // What happened during the meeting
    public string? NextSteps { get; set; }     // Action items for you or the client

    // Status & Follow-up Logic
    public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled;
    public bool RequiresFollowUp { get; set; } // checkbox: "Do we need another meeting?"
    public DateTime? SuggestedFollowUpDate { get; set; }

    public string? Participants { get; set; } // Simple comma-separated list
}
