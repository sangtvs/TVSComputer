using System.ComponentModel.DataAnnotations;

namespace WebElectrics.Models.Support;

public class SupportViewModel
{
    public IReadOnlyCollection<SupportFaqItem> Faqs { get; set; } = Array.Empty<SupportFaqItem>();
    public SupportContactViewModel Contact { get; set; } = new();
}

public class SupportFaqItem
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class SupportContactViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [StringLength(150, ErrorMessage = "Họ tên tối đa 150 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Mã đơn hàng (nếu có)")]
    public string? OrderNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại yêu cầu")]
    [Display(Name = "Loại yêu cầu")]
    public string Topic { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [StringLength(200)]
    [Display(Name = "Tiêu đề")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng mô tả chi tiết yêu cầu")]
    [StringLength(2000)]
    [Display(Name = "Mô tả chi tiết")]
    public string Description { get; set; } = string.Empty;
}

