using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Services.Invoices.Models;

namespace WebElectrics.Services.Invoices;

public class InvoiceService : IInvoiceService
{
    private readonly IWebHostEnvironment _environment;
    private readonly IEmailSenderService _emailSender;
    private readonly ILogger<InvoiceService> _logger;
    private readonly string _invoiceDirectory;

    static InvoiceService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public InvoiceService(
        IWebHostEnvironment environment,
        IEmailSenderService emailSender,
        ILogger<InvoiceService> logger)
    {
        _environment = environment;
        _emailSender = emailSender;
        _logger = logger;
        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        _invoiceDirectory = Path.Combine(webRoot, "invoices");
    }

    public string GetInvoiceFileName(string orderNumber)
    {
        return $"INV-{SanitizeFileName(orderNumber)}.pdf";
    }

    public string GetInvoiceFilePath(string orderNumber)
    {
        return Path.Combine(_invoiceDirectory, GetInvoiceFileName(orderNumber));
    }

    public async Task<InvoiceGenerationResult> GenerateInvoiceAsync(Order order)
    {
        Directory.CreateDirectory(_invoiceDirectory);

        var filePath = GetInvoiceFilePath(order.OrderNumber);
        var fileName = Path.GetFileName(filePath);

        if (File.Exists(filePath))
        {
            var existingContent = await File.ReadAllBytesAsync(filePath);
            return new InvoiceGenerationResult(fileName, filePath, existingContent);
        }

        var model = MapToDocumentModel(order);
        var document = new InvoiceDocument(model, ResolveLogoPath());

        await using var stream = new MemoryStream();
        document.GeneratePdf(stream);
        var content = stream.ToArray();
        await File.WriteAllBytesAsync(filePath, content);

        _logger.LogInformation("Generated invoice for order {OrderNumber} at {FilePath}", order.OrderNumber, filePath);

        return new InvoiceGenerationResult(fileName, filePath, content);
    }

    public async Task SendInvoiceEmailAsync(Order order, InvoiceGenerationResult invoice)
    {
        var attachments = new[]
        {
            new EmailAttachment(invoice.FileName, "application/pdf", invoice.Content)
        };

        var subject = $"Hóa đơn đơn hàng #{order.OrderNumber} - TVS Computer";
        var body = BuildInvoiceEmailBody(order);

        await _emailSender.SendEmailAsync(order.ShippingEmail, subject, body, attachments);
        _logger.LogInformation("Invoice email sent for order {OrderNumber} to {Email}", order.OrderNumber, order.ShippingEmail);
    }

    public async Task SendInvoiceCancellationEmailAsync(Order order)
    {
        var subject = $"Thông báo hủy hóa đơn cho đơn hàng #{order.OrderNumber}";
        var body = BuildInvoiceCancellationEmail(order);
        await _emailSender.SendEmailAsync(order.ShippingEmail, subject, body);
        _logger.LogInformation("Invoice cancellation email sent for order {OrderNumber} to {Email}", order.OrderNumber, order.ShippingEmail);
    }

    public void DeleteInvoiceIfExists(string invoiceFilePath)
    {
        if (File.Exists(invoiceFilePath))
        {
            File.Delete(invoiceFilePath);
            _logger.LogInformation("Invoice file {Path} deleted.", invoiceFilePath);
        }
    }

    private InvoiceDocumentModel MapToDocumentModel(Order order)
    {
        var invoiceNumber = GetInvoiceFileName(order.OrderNumber).Replace(".pdf", string.Empty);
        var issuedAt = order.UpdatedAt ?? DateTimeOffset.UtcNow;
        var addressParts = new[]
        {
            order.ShippingAddress,
            order.ShippingWard,
            order.ShippingDistrict,
            order.ShippingProvince
        }
        .Where(part => !string.IsNullOrWhiteSpace(part))
        .ToArray();

        var items = order.Items
            .Select((item, index) => new InvoiceDocumentItem(
                index + 1,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.TotalPrice))
            .ToList();

        return new InvoiceDocumentModel(
            invoiceNumber,
            issuedAt,
            order.ShippingName,
            order.ShippingPhone,
            order.ShippingEmail,
            string.Join(", ", addressParts),
            GetPaymentMethodLabel(order.PaymentMethod),
            order.SubTotal,
            order.ShippingFee,
            order.DiscountAmount,
            order.TotalAmount,
            items);
    }

    private string? ResolveLogoPath()
    {
        var possibleFiles = new[]
        {
            Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, "uploads", "logo", "tvs-logo.png"),
            Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, "uploads", "logo", "tvs-logo.jpg")
        };

        return possibleFiles.FirstOrDefault(File.Exists);
    }

    private static string GetPaymentMethodLabel(PaymentMethod method)
    {
        return method switch
        {
            PaymentMethod.Cod => "Thanh toán khi nhận hàng (COD)",
            PaymentMethod.VnPay => "VNPay - Thanh toán trực tuyến",
            _ => "Khác"
        };
    }

    private static string BuildInvoiceEmailBody(Order order)
    {
        var culture = CultureInfo.GetCultureInfo("vi-VN");
        return $"""
            <p>Xin chào {order.ShippingName},</p>
            <p>Cảm ơn bạn đã mua hàng tại TVS Computer!</p>
            <p>Đơn hàng <strong>#{order.OrderNumber}</strong> của bạn đã được xác nhận và thanh toán thành công.</p>
            <p>Vui lòng xem hóa đơn chi tiết trong file đính kèm.</p>
            <p><strong>Tổng thanh toán:</strong> {order.TotalAmount.ToString("N0", culture)}₫</p>
            <p>Mọi thắc mắc vui lòng liên hệ: support@tvscomputer.com</p>
            <p>Trân trọng,<br/>Đội ngũ TVS Computer</p>
        """;
    }

    private static string BuildInvoiceCancellationEmail(Order order)
    {
        return $"""
            <p>Xin chào {order.ShippingName},</p>
            <p>TVS Computer xin thông báo hóa đơn điện tử cho đơn hàng <strong>#{order.OrderNumber}</strong> đã được hủy theo yêu cầu hủy đơn hàng.</p>
            <p>Nếu bạn đã thanh toán qua VNPay, khoản thanh toán sẽ được hoàn lại theo chính sách trong 3-5 ngày làm việc.</p>
            <p>Nếu cần hỗ trợ thêm, vui lòng liên hệ hỗ trợ@tvscomputer.com.</p>
            <p>Trân trọng,<br/>Đội ngũ TVS Computer</p>
        """;
    }

    private static string SanitizeFileName(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        return new string(value.Select(ch => invalidChars.Contains(ch) ? '-' : ch).ToArray());
    }
}

