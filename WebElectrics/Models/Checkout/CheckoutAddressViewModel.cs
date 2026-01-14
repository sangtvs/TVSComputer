using System.ComponentModel.DataAnnotations;

namespace WebElectrics.Models.Checkout;

public class CheckoutAddressViewModel
{
    [Required(ErrorMessage = "Họ tên người nhận không được để trống")]
    [StringLength(150, ErrorMessage = "Họ tên tối đa 150 ký tự")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    [RegularExpression(@"^(0|\+84)(\d{9,10})$", ErrorMessage = "Số điện thoại phải đúng định dạng Việt Nam")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn Tỉnh/Thành phố")]
    public string Province { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn Quận/Huyện")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn Phường/Xã")]
    public string Ward { get; set; } = string.Empty;

    [Required(ErrorMessage = "Địa chỉ chi tiết không được để trống")]
    [StringLength(255, ErrorMessage = "Địa chỉ tối đa 255 ký tự")]
    public string StreetAddress { get; set; } = string.Empty;

    public bool SaveAsDefault { get; set; }
    public string? Note { get; set; }
}

