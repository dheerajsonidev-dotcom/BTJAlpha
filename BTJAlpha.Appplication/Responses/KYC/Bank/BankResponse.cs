using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Responses.Kyc.Bank
{
    public class BankResponse
    {
        public string BankName { get; set; }
        public string AccountHolderName { get; set; }
        public string AccountNumber { get; set; }
        public string IfscOrSwiftCode { get; set; }
    }


}
