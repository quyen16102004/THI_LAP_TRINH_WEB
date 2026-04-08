using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Sales;
using SV22T1020724.Shop.AppCodes;
using SV22T1020724.Shop.Models.ViewModels;

namespace SV22T1020724.Shop.Controllers
{
    /// <summary>
    /// Quản lý việc đặt hàng, xem lịch sử và chi tiết đơn đặt hàng của khách
    /// </summary>
    
    [Authorize(AuthenticationSchemes = "CustomerCookie")]
    public class OrderController : Controller
    {
        /// <summary> 
        /// Hiển thị giao diện thanh toán & đặt hàng (Checkout)
        /// Chuyển từ CartController sang đây cho chuẩn logic.
        /// </summary>
        public async Task<IActionResult> Checkout()
        {
            var cart = ShoppingCartService.GetShoppingCart();
            if (cart == null || !cart.Any())
                cart = new List<OrderDetailViewInfo>();

            var userIdString = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            int.TryParse(userIdString, out int customerId);

            var customer = await PartnerDataService.GetCustomerAsync(customerId);

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();

            var model = new CheckoutViewModel
            {
                CartItems = cart,
                TotalPrice = cart.Sum(x => x.SalePrice * x.Quantity),
                ShippingFee = 30000,
                CustomerName = customer?.CustomerName,
                Phone = customer?.Phone,
                Address = customer?.Address,
                Province = customer?.Province
            };

            return View(model);
        }

        /// <summary>
        /// Xử lý tạo đơn hàng mới vào DB khi khách bấm "Xác nhận đặt hàng"
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateOrder(string receiverName, string deliveryProvince, string deliveryAddress, string paymentMethod)
        {
            var cart = ShoppingCartService.GetShoppingCart();
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            var userIdString = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            int.TryParse(userIdString, out int customerId);

            int orderId = await SalesDataService.AddOrderAsync(customerId, deliveryProvince, deliveryAddress);

            if (orderId > 0)
            {
                foreach (var item in cart)
                {
                    var detail = new OrderDetail
                    {
                        OrderID = orderId,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    };
                    await SalesDataService.AddDetailAsync(detail);
                }

                ShoppingCartService.ClearCart();
                return RedirectToAction("History");
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi tạo đơn hàng. Vui lòng thử lại!");
            return RedirectToAction("Checkout");
        }

        /// <summary>
        /// Hiển thị danh sách lịch sử các đơn hàng cá nhân của khách
        /// Đổi tên Index -> History cho đúng ngữ nghĩa phía User
        /// </summary>
        public async Task<IActionResult> History(int page = 1, int pageSize = 10, int status = 0)
        {
            var userIdString = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            if (!int.TryParse(userIdString, out int customerId))
            {
                return RedirectToAction("Login", "User");
            }

            var customer = await PartnerDataService.GetCustomerAsync(customerId);
            if (customer == null) return RedirectToAction("Login", "User");

            var input = new OrderSearchInput()
            {
                Page = page,
                PageSize = pageSize,
                Status = (OrderStatusEnum)status,
                CustomerID = customer.CustomerID,
                SearchValue = ""
            };

            var result = await SalesDataService.ListOrdersAsync(page, input);

            ViewBag.Status = status;
            ViewBag.CurrentPage = page;
            ViewBag.RowCount = result.RowCount;
            ViewBag.PageSize = pageSize;
            ViewBag.PageCount = result.PageCount;

            return View(result.DataItems);
        }

        /// <summary>
        /// Xem chi tiết và trạng thái một đơn hàng cụ thể
        /// </summary>
        /// <param name="id">Mã đơn hàng</param>
        public async Task<IActionResult> Detail(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
            {
                return RedirectToAction("History");
            }
            var userData = User.GetUserData();
            if (userData == null || order.CustomerID.ToString() != userData.UserId)
            {
                TempData["Error"] = "Bạn không có quyền xem đơn hàng này!";
                return RedirectToAction("History");
            }

            var details = await SalesDataService.ListDetailsAsync(id);

            ViewBag.OrderDetails = details;

            return View(order);
        }
        /// <summary>
        /// Khách hàng tự hủy đơn hàng (chỉ được hủy khi đang chờ duyệt)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            // Lấy thông tin đơn hàng
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null) return RedirectToAction("History");

            // Kiểm tra quyền sở hữu (chỉ chủ đơn hàng mới được hủy)
            var userIdString = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            if (int.TryParse(userIdString, out int customerId) && order.CustomerID == customerId)
            {
                // Chỉ cho phép hủy nếu trạng thái là 1 (Init / Chờ duyệt)
                if ((int)order.Status == 1)
                {
                    // Gọi hàm hủy đơn hàng từ tầng DataService (bạn kiểm tra lại tên hàm cho khớp nhé)
                    await SalesDataService.CancelOrderAsync(id);
                }
            }

            // Load lại trang chi tiết để thấy trạng thái mới (Đã hủy)
            return RedirectToAction("Detail", new { id = id });
        }
    }
}