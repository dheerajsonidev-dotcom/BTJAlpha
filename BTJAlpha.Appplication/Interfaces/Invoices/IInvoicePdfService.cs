using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Application.Interfaces.Invoices
{
    public interface IInvoicePdfService
    {
        byte[] Generate(InvoicePdfDto invoice);

    }
}
