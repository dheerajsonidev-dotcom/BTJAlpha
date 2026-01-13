using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Requests.Clients
{
    public class UpdateClientStatusRequest
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}
