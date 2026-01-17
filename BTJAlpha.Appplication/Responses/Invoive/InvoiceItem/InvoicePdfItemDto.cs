using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Responses.Invoive.InvoiceItem
{
    public class InvoicePdfItemDto
    {
        public string Service { get; set; }
        public string Detail { get; set; }
        public int Cost { get; set; }
    }
}
