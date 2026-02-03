using BTJAlpha.Application.Responses.Clients.Address;
using System;

namespace BTJAlpha.Application.Responses.Registrations
{
    public class TraineeRegistrationResponse
    {
        public Guid Id { get; set; }

        public string StudentName { get; set; }
        public string CollegeName { get; set; }
        public string Stream { get; set; }
        public int PassingYear { get; set; }
        public string Course { get; set; }
        public string Notes { get; set; }

        public decimal TotalFee { get; set; }
        public decimal PaidFee { get; set; }

        // Calculated field (from backend)
        public decimal RemainingFee { get; set; }

        public AddressResponse Address { get; set; }   // ✅ FULL ADDRESS
        public DateTime CreatedOn { get; set; }
    }
}
