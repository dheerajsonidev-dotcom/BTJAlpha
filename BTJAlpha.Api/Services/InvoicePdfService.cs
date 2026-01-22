using BTJAlpha.Application.Interfaces.Invoices;
using BTJAlpha.Application.Responses.Invoice;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class InvoicePdfService : IInvoicePdfService
{
    private const string LogoPath = "wwwroot/assets/images/btjlogo.jpg";
    private const string StampPath = "wwwroot/assets/images/btjlogo.png";

    public byte[] Generate(InvoicePdfDto model)
    {
        decimal cgst = model.IsGstIncluded ? model.SubTotal * 0.09m : 0;
        decimal sgst = model.IsGstIncluded ? model.SubTotal * 0.09m : 0;
        decimal total = model.SubTotal + cgst + sgst;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                // ================= FOOTER =================
                page.Footer()
                    .AlignCenter()
                    .Text("For any query, please contact this number: +91 9310228489")
                    .FontSize(10)
                    .FontColor(Colors.Grey.Medium);

                page.Content().Layers(layers =>
                {
                    // ================= WATERMARK =================
                    layers.Layer()
                        .AlignCenter()
                        .AlignMiddle()
                        .Width(300)
                        .Image(StampPath, ImageScaling.FitArea);

                    // ================= MAIN CONTENT =================
                    layers.PrimaryLayer().Column(col =>
                    {
                        col.Spacing(20);

                        // ================= HEADER =================
                        col.Item().Row(row =>
                        {
                            row.ConstantItem(120)
                                .Height(60)
                                .Image(LogoPath, ImageScaling.FitArea);

                            // Right-aligned vertical stack for header texts
                            row.RelativeItem().AlignRight().Column(headerCol =>
                            {
                                headerCol.Item().Text("INVOICE")
                                    .Bold()
                                    .FontSize(16)
                                    .FontColor(Colors.Indigo.Darken2);
                                //.PaddingBottom(5);

                                headerCol.Item().Text("CIN : U62099UP2025PTC215855")
                                    .Bold()
                                    .FontSize(10)
                                    .FontColor(Colors.Indigo.Darken2);
                                    //.PaddingBottom(2);

                                headerCol.Item().Text("GSTIN : 09AANCB2020R1ZB")
                                    .Bold()
                                    .FontSize(10)
                                    .FontColor(Colors.Indigo.Darken2);
                            });
                        });

                        // ================= FROM / TO =================
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Border(1).Padding(10).Column(c =>
                            {
                                c.Item().Text("Your details :")
                                    .Bold()
                                    .FontColor(Colors.Indigo.Darken2);

                                c.Item().Text("FROM")
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Medium);

                                c.Item().Text("BTJ ALPHA TECHNOLOGY").Bold();
                                c.Item().Text("PVT. LTD.").Bold();
                                c.Item().Text("G-2, D-42, D Block, Sector 2,");
                                c.Item().Text("Noida -201301, Uttar Pradesh");
                                c.Item().Text("India");
                                c.Item().Text("www.btjalphatechnology.com");
                            });

                            row.RelativeItem().Border(1).Padding(10).Column(c =>
                            {
                                c.Item().Text("Client's details :")
                                    .Bold()
                                    .FontColor(Colors.Indigo.Darken2);

                                c.Item().Text("TO")
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Medium);

                                c.Item().Text(model.ClientCompany).Bold();
                                c.Item().Text(model.ClientName);
                                c.Item().Text(model.ClientAddress);
                                //c.Item().Text("Street, City");
                                c.Item().Text("India");
                            });
                        });

                        // ================= INVOICE META =================
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text(text =>
                            {
                                text.Span("Invoice No : ");
                                text.Span(model.InvoiceNumber).Bold();
                            });

                            row.RelativeItem().AlignRight().Text(text =>
                            {
                                text.Span("Invoice Date : ");
                                text.Span(model.IssueDate.ToString("dd MMM yyyy")).Bold();
                            });
                        });

                        // ================= ITEMS TABLE =================
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(4);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                            });

                            table.Header(h =>
                            {
                                HeaderCell(h, "Item");
                                HeaderCell(h, "Quantity");
                                HeaderCell(h, "Rate");
                                HeaderCell(h, "Subtotal");
                            });

                            foreach (var item in model.Items)
                            {
                                BodyCell(table, item.Service);
                                BodyCell(table, "1");
                                BodyCell(table, $"₹ {item.Cost:N2}");
                                BodyCell(table, $"₹ {item.Cost:N2}");
                            }
                        });

                        // ================= SUMMARY =================
                        col.Item().AlignRight().Width(220).Border(1).Padding(10).Column(c =>
                        {
                            SummaryRow(c, "Subtotal", model.SubTotal);

                            if (model.IsGstIncluded)
                            {
                                SummaryRow(c, "CGST (9%)", cgst);
                                SummaryRow(c, "SGST (9%)", sgst);
                            }

                            c.Item().LineHorizontal(1);
                            SummaryRow(c, "Total", total, true);
                        });
                    });
                });
            });
        }).GeneratePdf();
    }

    // ================= HELPERS =================

    private static void HeaderCell(TableCellDescriptor h, string text)
    {
        h.Cell()
            .BorderBottom(1)
            .Padding(5)
            .Text(text)
            .Bold();
    }

    private static void BodyCell(TableDescriptor t, string text)
    {
        t.Cell()
            .BorderBottom(1)
            .Padding(5)
            .Text(text);
    }

    private static void SummaryRow(
        ColumnDescriptor c,
        string label,
        decimal value,
        bool bold = false)
    {
        c.Item().Row(r =>
        {
            var left = r.RelativeItem().Text(label);
            var right = r.ConstantItem(80).AlignRight().Text($"₹ {value:N2}");

            if (bold)
            {
                left.Bold();
                right.Bold();
            }
        });
    }
}
