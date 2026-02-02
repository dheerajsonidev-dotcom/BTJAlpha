using BTJAlpha.Application.Responses.Kyc.Bank;
using BTJAlpha.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Responses.Kyc
{
    public class KycResponse
    {
        public Guid KycId { get; set; }
        public Guid ClientId { get; set; }
        public string ClientName { get; set; }
        public string CinNumber { get; set; }
        public string PanNumber { get; set; }
        public string GstNumber { get; set; }

        public KycStatus KycStatus { get; set; }
        public string VerificationNotes { get; set; }

        public BankResponse Bank { get; set; }
    }


}
