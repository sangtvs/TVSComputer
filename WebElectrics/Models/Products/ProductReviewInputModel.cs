using System.ComponentModel.DataAnnotations;

namespace WebElectrics.Models.Products;

public class ProductReviewInputModel
{
    [Required]
    [Range(typeof(decimal), "0.5", "5.0", ErrorMessage = "Vui lòng chọn số sao từ 0.5 đến 5.0")]
    public decimal Rating { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá")]
    [MaxLength(2000, ErrorMessage = "Nội dung đánh giá không được vượt quá 2000 ký tự")]
    public string Content { get; set; } = string.Empty;
}


