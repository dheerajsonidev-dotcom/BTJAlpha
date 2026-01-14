
using BTJAlpha.Domain.Entities.Clients;

namespace BTJAlpha.Application.Requests.Meeting;

public class CreateMeetingRequest
{
    public Guid? ProjectId { get; set; } 
    public Guid? ClientId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }=string.Empty;
    public string MeetingType { get; set; } = null!; // Client, Internal, Vendor, Invoice, Payment, Review
    public DateTime MeetingDate { get; set; }
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public string Status { get; set; } = "Scheduled";
    public string? Notes { get; set; }
    public bool IsFollowUpRequired { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public string Participants { get; set; }
}
