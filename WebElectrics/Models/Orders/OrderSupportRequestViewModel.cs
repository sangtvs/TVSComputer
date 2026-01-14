using System.ComponentModel.DataAnnotations;

namespace WebElectrics.Models.Orders;

public class OrderSupportRequestViewModel
{
    public Guid OrderId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại hỗ trợ")]
    [Display(Name = "Loại hỗ trợ")]
    public string Topic { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng mô tả vấn đề bạn gặp phải")]
    [StringLength(1000)]
    [Display(Name = "Mô tả chi tiết")]
    public string Description { get; set; } = string.Empty;
}

