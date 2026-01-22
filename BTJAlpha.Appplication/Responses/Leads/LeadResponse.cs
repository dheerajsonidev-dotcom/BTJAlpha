using BTJAlpha.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Responses.Leads
{
    public class LeadResponse
    {
        public Guid Id { get; set; }
        public string ContactName { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Source { get; set; }
        public LeadStatus Status { get; set; }
        public string Requirements { get; set; }
        public decimal EstimatedValue { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
