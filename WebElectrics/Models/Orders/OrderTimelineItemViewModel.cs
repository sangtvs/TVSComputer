using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Orders;

public class OrderTimelineItemViewModel
{
    public OrderStatus Status { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset? Timestamp { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsCurrent { get; set; }
}

