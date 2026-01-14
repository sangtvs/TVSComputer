namespace WebElectrics.Models.Support;

public static class SupportContent
{
    public static IReadOnlyCollection<SupportFaqItem> GetFaqs() => new[]
    {
        new SupportFaqItem
        {
            Category = "Đặt hàng & Thanh toán",
            Question = "Tôi có thể thanh toán bằng những hình thức nào?",
            Answer = "TVS Computer hỗ trợ hai hình thức: COD - thanh toán khi nhận hàng và VNPay - thanh toán trực tuyến bằng thẻ ATM nội địa hoặc thẻ quốc tế."
        },
        new SupportFaqItem
        {
            Category = "Đặt hàng & Thanh toán",
            Question = "Tôi có thể thay đổi hoặc huỷ đơn hàng như thế nào?",
            Answer = "Bạn có thể vào trang 'Đơn hàng của tôi', chọn đơn cần hủy và gửi yêu cầu huỷ. Đơn hàng chỉ có thể hủy khi đang ở trạng thái Chờ xác nhận hoặc Đã xác nhận."
        },
        new SupportFaqItem
        {
            Category = "Vận chuyển & Giao hàng",
            Question = "Thời gian giao hàng dự kiến là bao lâu?",
            Answer = "Khu vực nội thành TP.HCM: 2-6 giờ làm việc. Các tỉnh/thành khác: 24-72 giờ làm việc tuỳ địa điểm."
        },
        new SupportFaqItem
        {
            Category = "Vận chuyển & Giao hàng",
            Question = "Phí vận chuyển được tính như thế nào?",
            Answer = "Đơn hàng từ 5.000.000đ sẽ được miễn phí vận chuyển. Đơn hàng dưới mức này sẽ áp dụng phí cố định 30.000đ."
        },
        new SupportFaqItem
        {
            Category = "Bảo hành & Đổi trả",
            Question = "Chính sách đổi trả của TVS Computer ra sao?",
            Answer = "Bạn được đổi mới trong vòng 7 ngày nếu sản phẩm lỗi do nhà sản xuất. Sau thời gian này, TVS Computer hỗ trợ bảo hành theo chính sách của hãng."
        },
        new SupportFaqItem
        {
            Category = "Bảo hành & Đổi trả",
            Question = "Tôi cần làm gì khi sản phẩm bị lỗi?",
            Answer = "Vui lòng liên hệ hotline 1900-6868 hoặc gửi yêu cầu hỗ trợ tại đây. Chuẩn bị sẵn mã đơn hàng và mô tả lỗi chi tiết để chúng tôi hỗ trợ nhanh nhất."
        }
    };
}

