using System;
using System.Globalization;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WebElectrics.Services.Invoices.Models;

namespace WebElectrics.Services.Invoices;

internal class InvoiceDocument : IDocument
{
    private readonly InvoiceDocumentModel _model;
    private readonly string? _logoPath;

    public InvoiceDocument(InvoiceDocumentModel model, string? logoPath)
    {
        _model = model;
        _logoPath = File.Exists(logoPath ?? string.Empty) ? logoPath : null;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(40);
            page.Size(PageSizes.A4);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(12));

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                if (!string.IsNullOrWhiteSpace(_logoPath))
                {
                    column.Item().AlignLeft().MaxHeight(60).Image(_logoPath);
                }
                else
                {
                    column.Item().Text("TVS Computer").FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);
                }

                column.Item().Text("TVS Computer").SemiBold();
                column.Item().Text("123 Trần Hưng Đạo, Q1, TP.HCM");
                column.Item().Text("Hotline: 1900-6868");
                column.Item().Text("Email: support@tvscomputer.com");
            });

            row.RelativeItem().AlignRight().Column(column =>
            {
                column.Spacing(4);
                column.Item().AlignRight().Text("HÓA ĐƠN BÁN HÀNG").FontSize(18).SemiBold();
                column.Item().AlignRight().Text($"Mã hóa đơn: {_model.InvoiceNumber}");
                column.Item().AlignRight().Text($"Ngày xuất: {_model.IssuedAt.ToLocalTime():dd/MM/yyyy HH:mm}");
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(16);

            column.Item().Row(row =>
            {
                row.RelativeItem().Column(customer =>
                {
                    customer.Spacing(4);
                    customer.Item().Text("Thông tin khách hàng").SemiBold();
                    customer.Item().Text(_model.CustomerName);
                    customer.Item().Text($"Điện thoại: {_model.CustomerPhone}");
                    customer.Item().Text($"Email: {_model.CustomerEmail}");
                    customer.Item().Text(_model.CustomerAddress);
                });

                row.RelativeItem().AlignRight().Column(payment =>
                {
                    payment.Spacing(4);
                    payment.Item().Text("Thanh toán").SemiBold();
                    payment.Item().Text(_model.PaymentMethodLabel);
                });
            });

            column.Item().Element(ComposeItemsTable);
            column.Item().Element(ComposeTotals);
        });
    }

    private void ComposeItemsTable(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(30);
                columns.RelativeColumn(3);
                columns.ConstantColumn(50);
                columns.RelativeColumn(2);
                columns.RelativeColumn(2);
            });

            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("STT").SemiBold();
                header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Sản phẩm").SemiBold();
                header.Cell().Background(Colors.Grey.Lighten3).Padding(6).AlignRight().Text("SL").SemiBold();
                header.Cell().Background(Colors.Grey.Lighten3).Padding(6).AlignRight().Text("Đơn giá").SemiBold();
                header.Cell().Background(Colors.Grey.Lighten3).Padding(6).AlignRight().Text("Thành tiền").SemiBold();
            });

            foreach (var item in _model.Items)
            {
                table.Cell().Padding(6).Text(item.Index.ToString());
                table.Cell().Padding(6).Text(item.ProductName);
                table.Cell().Padding(6).AlignRight().Text(item.Quantity.ToString());
                table.Cell().Padding(6).AlignRight().Text(FormatCurrency(item.UnitPrice));
                table.Cell().Padding(6).AlignRight().Text(FormatCurrency(item.TotalPrice));
            }
        });
    }

    private void ComposeTotals(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);

            column.Item().Row(row =>
            {
                row.RelativeItem();
                row.ConstantItem(160).Column(col =>
                {
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Tạm tính:");
                        r.RelativeItem().AlignRight().Text(FormatCurrency(_model.Subtotal)).SemiBold();
                    });

                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Phí vận chuyển:");
                        r.RelativeItem().AlignRight().Text(FormatCurrency(_model.ShippingFee)).SemiBold();
                    });

                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Giảm giá:");
                        r.RelativeItem().AlignRight().Text($"- {FormatCurrency(_model.DiscountAmount)}").SemiBold().FontColor(Colors.Green.Darken2);
                    });

                    col.Item().LineHorizontal(0.75f).LineColor(Colors.Grey.Lighten3);

                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Thành tiền:").SemiBold();
                        r.RelativeItem().AlignRight().Text(FormatCurrency(_model.TotalAmount)).FontSize(14).SemiBold().FontColor(Colors.Red.Medium);
                    });
                });
            });

            column.Item().PaddingTop(12).Text("Xin cảm ơn quý khách đã mua sắm tại TVS Computer!").Italic();
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);
            column.Item().AlignRight().Text("TVS Computer").SemiBold();
            column.Item().AlignRight().Text("Đại diện (Ký tên)");
            column.Item().AlignCenter().Text("Hóa đơn được phát hành điện tử, không cần chữ ký tay.").FontSize(10).FontColor(Colors.Grey.Darken1);
        });
    }

    private static string FormatCurrency(decimal value)
    {
        return string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0}₫", value);
    }
}

