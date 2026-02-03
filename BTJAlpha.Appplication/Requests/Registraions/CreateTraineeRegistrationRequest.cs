using BTJAlpha.Application.Requests.Clients.Address;
using System;

namespace BTJAlpha.Application.Requests.Registrations
{
    public class CreateTraineeRegistrationRequest
    {
        public string StudentName { get; set; }
        public string CollegeName { get; set; }
        public string Stream { get; set; }
        public int PassingYear { get; set; }
        public string Course { get; set; }      
        public string Notes { get; set; }

        public decimal TotalFee { get; set; }
        public decimal PaidFee { get; set; }

        public CreateAddressRequest Address { get; set; }   // ✅ FULL ADDRESS
    }
}
