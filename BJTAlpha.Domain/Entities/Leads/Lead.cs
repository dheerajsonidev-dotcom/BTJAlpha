using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Domain.Entities.Leads
{
    public class Lead : FullAuditableEntity<Guid>
    {
        public string ContactName { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Source { get; set; } // Referral, LinkedIn, Website
        public LeadStatus Status { get; set; } = LeadStatus.New;
        public string Requirements { get; set; }
        public decimal EstimatedValue { get; set; }
    }
}
