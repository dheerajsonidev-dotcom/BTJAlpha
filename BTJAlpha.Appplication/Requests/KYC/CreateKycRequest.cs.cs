using BTJAlpha.Application.Requests.Kyc.Bank;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Requests.Kyc
{
    public class CreateKycCommand : IRequest<Result<Guid>>
    {
        public Guid ClientId { get; set; }

        public string CinNumber { get; set; }
        public string PanNumber { get; set; }
        public string GstNumber { get; set; }

        public CreateBankRequest Bank { get; set; }
    }


}
