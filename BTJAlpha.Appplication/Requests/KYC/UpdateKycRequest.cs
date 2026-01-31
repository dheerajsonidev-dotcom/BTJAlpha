using BTJAlpha.Application.Requests.Kyc.Bank;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Requests.Kyc
{
    public class UpdateKycRequest
    {
        public Guid KycId { get; set; }

        public string CinNumber { get; set; }
        public string PanNumber { get; set; }
        public string GstNumber { get; set; }

        public UpdateBankRequest Bank { get; set; }
    }

}
