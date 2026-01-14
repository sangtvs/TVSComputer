namespace WebElectrics.Services.Payments;

public record VnPayReturnResult(bool IsSuccess, string OrderNumber, string Message);

