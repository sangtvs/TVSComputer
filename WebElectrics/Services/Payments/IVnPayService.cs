namespace WebElectrics.Services.Payments;

public interface IVnPayService
{
    Task<string> CreatePaymentUrlAsync(Guid orderId, string ipAddress);
    Task<VnPayReturnResult> ProcessReturnAsync(IQueryCollection query);
}

