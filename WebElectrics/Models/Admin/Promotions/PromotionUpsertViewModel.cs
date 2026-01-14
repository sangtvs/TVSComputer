using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Promotions;

public class PromotionUpsertViewModel
{
    public Guid? PromotionId { get; set; }

    [Required]
    [StringLength(150)]
    [Display(Name = "Tên khuyến mãi")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Display(Name = "Mã khuyến mãi")]
    public string Code { get; set; } = string.Empty;

    [Display(Name = "Mô tả ngắn")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Điều kiện / ghi chú")]
    [StringLength(1000)]
    public string? Conditions { get; set; }

    [Display(Name = "Loại khuyến mãi")]
    [Required]
    public PromotionDiscountType DiscountType { get; set; } = PromotionDiscountType.Percentage;

    [Display(Name = "Giá trị giảm")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá trị phải lớn hơn hoặc bằng 0.")]
    public decimal DiscountValue { get; set; }

    [Display(Name = "Đơn hàng tối thiểu (VNĐ)")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá trị phải lớn hơn hoặc bằng 0.")]
    public decimal? MinimumOrderAmount { get; set; }

    [Display(Name = "Số lượt sử dụng tối đa")]
    [Range(1, int.MaxValue, ErrorMessage = "Giá trị phải lớn hơn 0.")]
    public int? MaxUsage { get; set; }

    [Display(Name = "Áp dụng cho đơn hàng đầu tiên")]
    public bool IsForFirstPurchase { get; set; }

    [Display(Name = "Yêu cầu số đơn đã hoàn tất")]
    [Range(0, int.MaxValue, ErrorMessage = "Giá trị phải lớn hơn hoặc bằng 0.")]
    public int? RequiredCompletedOrders { get; set; }

    [Display(Name = "Bắt đầu từ")]
    [DataType(DataType.DateTime)]
    public DateTimeOffset StartDate { get; set; } = DateTimeOffset.UtcNow;

    [Display(Name = "Kết thúc lúc")]
    [DataType(DataType.DateTime)]
    public DateTimeOffset EndDate { get; set; } = DateTimeOffset.UtcNow.AddMonths(1);

    [Display(Name = "Đang kích hoạt")]
    public bool IsActive { get; set; } = true;

    public IEnumerable<SelectListItem>? DiscountTypeOptions { get; set; }
}

