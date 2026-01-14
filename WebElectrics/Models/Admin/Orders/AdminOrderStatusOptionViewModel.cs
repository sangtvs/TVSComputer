using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Orders;

public class AdminOrderStatusOptionViewModel
{
    public OrderStatus Value { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool RequiresNote { get; set; }
    public bool IsDanger { get; set; }
    public bool IsSuccess { get; set; }
}
