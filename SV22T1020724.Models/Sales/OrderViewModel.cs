using SV22T1020724.Models.Sales;

namespace SV22T1020724.Shop.Models.ViewModels
{
    /// <summary>
    /// Dùng để truyền dữ liệu cho khách hàng xem lịch sử và chi tiết đơn đặt hàng của mình
    /// </summary>
    public class OrderViewModel
    {
        /// <summary>
        /// Danh sách mặt hàng đã được đặt trong đơn hàng này
        /// </summary>
        public List<OrderDetailViewInfo> CartItems { get; set; } = new List<OrderDetailViewInfo>();
        /// <summary>
        /// Tổng tiền mà khách đã thanh toán cho đơn hàng này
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
        /// Đia chỉ nhận hàng của người nhận hàng
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Tỉnh thành nhận hàng của người nhận hàng
        /// </summary>
        public string? Province { get; set; }
    }
}