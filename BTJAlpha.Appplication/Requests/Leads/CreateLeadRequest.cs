using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Requests.Leads
{
    public class CreateLeadRequest
    {
        public string ContactName { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Source { get; set; }
        public string Requirements { get; set; }
        public decimal EstimatedValue { get; set; }
    }
}
