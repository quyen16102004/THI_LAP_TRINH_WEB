using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Shop.AppCodes;

namespace SV22T1020724.Shop.Controllers
{
    /// <summary>
    /// Quản lý giỏ hàng lưu trữ trong Session của khách hàng
    /// </summary>
    [Authorize]
    public class CartController : Controller
    {
        /// <summary>
        /// Hiển thị giao diện giỏ hàng với các mặt hàng đã được thêm vào trước đó (nếu có)
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var cart = ShoppingCartService.GetShoppingCart();
            return View(cart);
        }

        /// <summary>
        /// Thêm mặt hàng vào giỏ hàng
        /// POST: Vì thường ở trang Chi tiết sản phẩm, người dùng sẽ chọn số lượng và bấm nút Submit trong một <form>
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add(int id, int quantity = 1)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product != null)
            {
                var item = new SV22T1020724.Models.Sales.OrderDetailViewInfo
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Unit = product.Unit,
                    Photo = product.Photo,
                    Quantity = quantity,
                    SalePrice = product.Price
                };
                ShoppingCartService.AddCartItem(item);
            }
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Cập nhật số lượng của một mặt hàng trong giỏ
        /// POST: Vì trong file View Index.cshtml, tao viết code nút [+] và [-] nằm bên trong một <form method="post">
        /// </summary>
        [HttpPost]
        public IActionResult Update(int productId, int quantity)
        {
            var item = ShoppingCartService.GetCartItem(productId);
            if (item != null)
            {
                ShoppingCartService.UpdateCartItem(productId, quantity, item.SalePrice);
            }
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xoá 1 mặt hàng khỏi giỏ hàng
        /// GET: Vì ngoài giao diện nó là một cái nút dạng thẻ link <a href="/Cart/Remove/1">...</a>
        /// </summary>
        [HttpGet]
        public IActionResult Remove(int id)
        {
            ShoppingCartService.RemoveCartItem(id);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa toàn bộ giỏ hàng
        /// GET: Vì ngoài giao diện nó là một đường link <a href="/Cart/Clear">Xóa tất cả</a>
        /// </summary>
        [HttpGet]
        public IActionResult Clear()
        {
            ShoppingCartService.ClearCart();
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Mua ngay (Thêm 1 sản phẩm vào giỏ và nhảy thẳng vào giỏ)
        /// GET: Vì ở ngoài trang chủ / danh sách sản phẩm, nút "Mua ngay" thường chỉ là 1 thẻ link <a>
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> BuyNow(int id)
        {
            await Add(id, 1);
            return RedirectToAction("Checkout", "Order"); // đi thẳng Checkout
        }
    }
}