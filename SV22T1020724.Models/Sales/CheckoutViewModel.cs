using SV22T1020724.Models.Sales;

namespace SV22T1020724.Shop.Models.ViewModels
{
    /// <summary>
    /// Lớp dụng để truyền dữ liệu cho khách hàng chuẩn bị thanh toán & đặt hàng (Checkout)
    /// </summary>
    public class CheckoutViewModel
    {
        /// <summary>
        /// Chứa dữ liệu của các mặt hàng trong giỏ hàng (Cart) được lưu trữ trong Session của khách hàng
        /// </summary>
        public List<OrderDetailViewInfo> CartItems { get; set; } = new List<OrderDetailViewInfo>();
        /// <summary>
        /// Tổng số tiền mà khách phải thanh toán cho đơn hàng này
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// Phí vận chuyển cố định cho mỗi đơn hàng
        /// </summary>
        public decimal ShippingFee { get; set; }
        /// <summary>
        /// Tên người nhận hàng
        /// </summary>
        public string? CustomerName { get; set; }
        /// <summary>
        /// Số điện thoại liên hệ của người nhận hàng
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Địa chỉ nhận hàng của người nhận hàng
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Tỉnh thành nhận hàng của người nhận hàng
        /// </summary>
        public string? Province { get; set; }
    }
}