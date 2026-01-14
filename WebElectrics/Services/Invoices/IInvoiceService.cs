using System.Threading.Tasks;
using WebElectrics.Domain.Entities;
using WebElectrics.Services.Invoices.Models;

namespace WebElectrics.Services.Invoices;

public interface IInvoiceService
{
    Task<InvoiceGenerationResult> GenerateInvoiceAsync(Order order);
    Task SendInvoiceEmailAsync(Order order, InvoiceGenerationResult invoice);
    Task SendInvoiceCancellationEmailAsync(Order order);
    void DeleteInvoiceIfExists(string invoiceFilePath);
    string GetInvoiceFilePath(string orderNumber);
    string GetInvoiceFileName(string orderNumber);
}

