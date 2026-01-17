using BTJAlpha.Application.Interfaces.Invoices;
using BTJAlpha.Application.Responses.Invoice;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class InvoicePdfService : IInvoicePdfService
{
    public byte[] Generate(InvoicePdfDto model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Content().Column(col =>
                {
                    col.Spacing(20);

                    // LOGO
                    col.Item().AlignLeft().Text("Your Logo")
                        .Bold()
                        .FontSize(14)
                        .FontColor(Colors.Blue.Medium);

                    // FROM / TO
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Border(1).Padding(10).Column(c =>
                        {
                            c.Item().Text("Your details :").Bold().FontColor(Colors.Blue.Medium);
                            c.Item().Text("FROM").FontSize(8).FontColor(Colors.Grey.Medium);

                            c.Item().Text("IT Services Agency").Bold();
                            c.Item().Text("ABC Seller");
                            c.Item().Text("IT Services Agency Location");
                            c.Item().Text("Street, City");
                            c.Item().Text("India");
                            c.Item().Text("it@services-agency-email.com");
                        });

                        row.RelativeItem().Border(1).Padding(10).Column(c =>
                        {
                            c.Item().Text("Client's details :").Bold().FontColor(Colors.Blue.Medium);
                            c.Item().Text("TO").FontSize(8).FontColor(Colors.Grey.Medium);

                            c.Item().Text(model.ClientCompany).Bold();
                            c.Item().Text(model.ClientName);
                            c.Item().Text("Client Location");
                            c.Item().Text("Street, City");
                            c.Item().Text("India");
                        });
                    });

                    // INVOICE META
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"Invoice No : {model.InvoiceNumber}");
                        row.RelativeItem().AlignCenter().Text($"Invoice Date : {model.IssueDate:dd MMM yyyy}");
                        row.RelativeItem().AlignRight().Text($"Due Date : {model.IssueDate.AddDays(15):dd MMM yyyy}");
                    });

                    // ITEMS TABLE
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            HeaderCell(header, "Item");
                            HeaderCell(header, "HRS/QTY");
                            HeaderCell(header, "Rate");
                            HeaderCell(header, "Subtotal");
                        });

                        foreach (var item in model.Items)
                        {
                            BodyCell(table, item.Service);
                            BodyCell(table, "1");
                            BodyCell(table, $"₹ {item.Cost:N2}");
                            BodyCell(table, $"₹ {item.Cost:N2}");
                        }
                    });

                    // SUMMARY
                    col.Item().AlignRight().Width(220).Border(1).Padding(10).Column(c =>
                    {
                        c.Item().Text("Invoice Summary").Bold();

                        c.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Subtotal");
                            r.ConstantItem(80).AlignRight().Text($"₹ {model.SubTotal:N2}");
                        });

                        if (model.IsGstIncluded)
                        {
                            c.Item().Row(r =>
                            {
                                r.RelativeItem().Text("GST (18%)");
                                r.ConstantItem(80).AlignRight().Text($"₹ {model.GstAmount:N2}");
                            });
                        }

                        c.Item().LineHorizontal(1);

                        c.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Total").Bold();
                            r.ConstantItem(80).AlignRight().Text($"₹ {model.Total:N2}").Bold();
                        });
                    });
                });
            });
        }).GeneratePdf();
    }

    private static void HeaderCell(TableCellDescriptor header, string text)
    {
        header.Cell().BorderBottom(1).Padding(5).Text(text).Bold();
    }

    private static void BodyCell(TableDescriptor table, string text)
    {
        table.Cell().BorderBottom(1).Padding(5).Text(text);
    }
}
