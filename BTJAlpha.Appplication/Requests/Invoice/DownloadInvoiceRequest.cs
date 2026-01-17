using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Requests.Invoice
{
    public class DownloadInvoiceRequest
    {
        public Guid ClientId { get; set; }
        public bool IsGstIncluded { get; set; }
    }
}
