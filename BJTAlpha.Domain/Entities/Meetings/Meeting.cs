using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Projects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace YourProject.Domain.Entities.Meetings;

public class Meeting : FullAuditableEntity<Guid>
{
    public Guid? ProjectId { get; set; }
    public Guid? ClientId { get; set; }
    public virtual Project? Project { get; set; }
    public virtual Client? Client { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string MeetingType { get; set; } = null!; // Client, Internal, Vendor, Invoice, Payment, Review
    public DateTime MeetingDate { get; set; }
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public string Status { get; set; } = "Scheduled";
    public string? Notes { get; set; }
    public bool IsFollowUpRequired { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public  string Participants { get; set; }
}
