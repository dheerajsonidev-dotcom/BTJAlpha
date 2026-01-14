namespace BTJAlpha.Application.Requests.Meeting;

public class UpdateMeetingRequest
{
    // 🔴 REQUIRED FOR UPDATE
    public Guid Id { get; set; }

    // Foreign Keys
    public Guid? ProjectId { get; set; }
    public Guid? ClientId { get; set; }

    // Core Fields
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    public string MeetingType { get; set; } = null!;
    public DateTime MeetingDate { get; set; }

    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public string Status { get; set; } = null!;
    public string? Notes { get; set; }
    public bool IsFollowUpRequired { get; set; }
    public DateTime? FollowUpDate { get; set; }

    public string Participants { get; set; } = null!;
}
