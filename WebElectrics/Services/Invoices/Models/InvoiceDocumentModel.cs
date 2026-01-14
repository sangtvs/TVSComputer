using System;
using System.Collections.Generic;

namespace WebElectrics.Services.Invoices.Models;

public record InvoiceDocumentModel(
    string InvoiceNumber,
    DateTimeOffset IssuedAt,
    string CustomerName,
    string CustomerPhone,
    string CustomerEmail,
    string CustomerAddress,
    string PaymentMethodLabel,
    decimal Subtotal,
    decimal ShippingFee,
    decimal DiscountAmount,
    decimal TotalAmount,
    IReadOnlyList<InvoiceDocumentItem> Items);

public record InvoiceDocumentItem(int Index, string ProductName, int Quantity, decimal UnitPrice, decimal TotalPrice);

