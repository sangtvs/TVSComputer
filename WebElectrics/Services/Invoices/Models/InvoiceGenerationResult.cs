namespace WebElectrics.Services.Invoices.Models;

public record InvoiceGenerationResult(string FileName, string FilePath, byte[] Content);

