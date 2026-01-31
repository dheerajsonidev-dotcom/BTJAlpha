using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Requests.Kyc.Bank
{
    public class CreateBankRequest
    {
        public string BankName { get; set; }
        public string AccountHolderName { get; set; }
        public string AccountNumber { get; set; }
        public string IfscOrSwiftCode { get; set; }
    }


}
