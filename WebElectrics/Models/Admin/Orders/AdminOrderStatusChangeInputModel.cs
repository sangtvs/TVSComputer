using System;
using System.ComponentModel.DataAnnotations;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Orders;

public class AdminOrderStatusChangeInputModel
{
    [Required]
    public Guid OrderId { get; set; }

    [Required]
    public OrderStatus NewStatus { get; set; }

    [StringLength(1000)]
    public string? Note { get; set; }

    public string? ReturnUrl { get; set; }
}
