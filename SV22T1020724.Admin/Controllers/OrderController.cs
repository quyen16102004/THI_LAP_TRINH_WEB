using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Catalog;
using SV22T1020724.Models.Common;
using SV22T1020724.Models.Sales;
using SV22T1020724.Admin;
using System;
using System.Linq;
using System.Threading.Tasks;
using SV22T1020724.Admin.AppCodes;

namespace SV22T1020724.Admin.Controllers
{
    /// <summary>
    /// Cung cấp các chức năng quản lý dữ liệu liên quan đến đơn hàng.
    /// Yêu cầu tài khoản có quyền Administrator hoặc Sales.
    /// </summary>
    //[Area("Admin")]
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.Sales}")]
    public class OrderController : Controller
    {
        private const string ORDER_SEARCH = "OrderSearchInput";
        private const string PRODUCT_SEARCH = "SearchSellProduct";

        /// <summary>
        /// Hiển thị giao diện danh sách đơn hàng, có khôi phục trạng thái tìm kiếm từ Session.
        /// </summary>
        /// <returns>View Index kèm theo model chứa thông tin tìm kiếm, phân trang và trạng thái đơn hàng.</returns>
        public IActionResult Index()
        {
            try
            {
                var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
                if (input == null)
                    input = new OrderSearchInput
                    {
                        Page = 1,
                        PageSize = ApplicationContext.PageSize,
                        SearchValue = "",
                        Status = 0,
                        DateFrom = null,
                        DateTo = null,
                    };
                return View(input);
            }
            catch
            {
                return View(new OrderSearchInput { Page = 1, PageSize = ApplicationContext.PageSize, SearchValue = "", Status = 0 });
            }
        }

        /// <summary>
        /// Xử lý tìm kiếm và trả về danh sách đơn hàng theo điều kiện đầu vào.
        /// </summary>
        /// <param name="input">Model chứa từ khóa tìm kiếm, khoảng thời gian, trạng thái và thông tin phân trang.</param>
        /// <returns>View partial chứa danh sách đơn hàng hoặc thông báo lỗi nếu có Exception.</returns>
        public async Task<IActionResult> Search(OrderSearchInput input)
        {
            try
            {
                var result = await SalesDataService.ListOrdersAsync(input.Page, input);
                ApplicationContext.SetSessionData(ORDER_SEARCH, input);
                return View(result);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Có lỗi xảy ra khi tải dữ liệu: {ex.Message}</div>");
            }
        }

        /// <summary>
        /// Khởi tạo giao diện lập đơn hàng mới (tìm kiếm sản phẩm để đưa vào giỏ hàng).
        /// </summary>
        /// <returns>View Create kèm theo model chứa thông tin tìm kiếm sản phẩm mặc định.</returns>
        public IActionResult Create()
        {
            try
            {
                var input = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH);
                if (input == null)
                    input = new ProductSearchInput
                    {
                        Page = 1,
                        PageSize = ApplicationContext.PageSize,
                        SearchValue = "",
                    };
                return View(input);
            }
            catch
            {
                return View(new ProductSearchInput { Page = 1, PageSize = ApplicationContext.PageSize, SearchValue = "" });
            }
        }

        /// <summary>
        /// Xử lý tìm kiếm sản phẩm để chọn mua khi lập đơn hàng.
        /// </summary>
        /// <param name="input">Model chứa từ khóa tìm kiếm và thông tin phân trang sản phẩm.</param>
        /// <returns>View partial chứa danh sách sản phẩm tìm được.</returns>
        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            try
            {
                var result = await CatalogDataService.ListProductsAsync(input);
                ApplicationContext.SetSessionData(PRODUCT_SEARCH, input);
                return View(result);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Có lỗi xảy ra: {ex.Message}</div>");
            }
        }

        /// <summary>
        /// Hiển thị danh sách các mặt hàng đang có trong giỏ hàng.
        /// </summary>
        /// <returns>View partial chứa giỏ hàng hiện tại của người dùng.</returns>
        public IActionResult ShowCart()
        {
            try
            {
                var cart = ShoppingCartService.GetShoppingCart();
                return View(cart);
            }
            catch
            {
                return Content("<div class='alert alert-danger'>Lỗi giỏ hàng!</div>");
            }
        }

        /// <summary>
        /// Thêm một sản phẩm vào giỏ hàng.
        /// </summary>
        /// <param name="productId">Mã định danh của sản phẩm.</param>
        /// <param name="quantity">Số lượng cần mua.</param>
        /// <param name="price">Giá bán của sản phẩm.</param>
        /// <returns>Đối tượng JSON (ApiResult) thông báo kết quả thao tác (thành công hoặc thất bại kèm lỗi).</returns>
        [HttpPost]
        public async Task<IActionResult> AddCartItem(int productId, int quantity, decimal price)
        {
            try
            {
                if (quantity <= 0)
                    return Json(new ApiResult(0, "Số lượng phải lớn hơn 0"));
                if (price < 0)
                    return Json(new ApiResult(0, "Giá bán không hợp lệ!"));

                var product = await CatalogDataService.GetProductAsync(productId);

                if (product == null)
                    return Json(new ApiResult(0, "Sản phẩm không tồn tại!"));
                if (!product.IsSelling)
                    return Json(new ApiResult(0, "Sản phẩm không còn bán!"));

                ShoppingCartService.AddCartItem(new OrderDetailViewInfo()
                {
                    ProductID = productId,
                    ProductName = product.ProductName,
                    Quantity = quantity,
                    SalePrice = price,
                    Unit = product.Unit,
                    Photo = product.Photo ?? "nophoto.png"
                });
                return Json(new ApiResult(1));
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, "Lỗi hệ thống: " + ex.Message));
            }
        }

        /// <summary>
        /// Xóa một đơn hàng (chỉ thực hiện khi request là POST).
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng cần xóa.</param>
        /// <returns>Chuyển hướng về trang Index nếu xóa thành công, hoặc hiển thị View xác nhận nếu là GET.</returns>
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await SalesDataService.DeleteOrderAsync(id);
                    TempData["Message"] = "Xóa đơn hàng thành công!";
                    return RedirectToAction("Index");
                }

                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null) return RedirectToAction("Index");

                return PartialView(order);
            }
            catch
            {
                TempData["Error"] = "Lỗi hệ thống: Không thể xóa đơn hàng lúc này!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Hiển thị form cập nhật thông tin (số lượng, giá) của một mặt hàng trong giỏ.
        /// </summary>
        /// <param name="productId">Mã định danh của sản phẩm trong giỏ.</param>
        /// <returns>View partial chứa form cập nhật sản phẩm.</returns>
        public IActionResult EditCartItem(int productId = 0)
        {
            try
            {
                var item = ShoppingCartService.GetCartItem(productId);
                return PartialView(item);
            }
            catch
            {
                return Content("<div class='alert alert-danger'>Lỗi không thể tải dữ liệu!</div>");
            }
        }

        /// <summary>
        /// Cập nhật số lượng và giá bán của một mặt hàng trong giỏ hàng.
        /// </summary>
        /// <param name="productId">Mã định danh của sản phẩm.</param>
        /// <param name="quantity">Số lượng mới.</param>
        /// <param name="salePrice">Giá bán mới.</param>
        /// <returns>Đối tượng JSON (ApiResult) thông báo kết quả thao tác.</returns>
        [HttpPost]
        public IActionResult UpdateCartItem(int productId, int quantity, decimal salePrice)
        {
            try
            {
                // Đã xóa cái if (Request.Method == "POST") thừa ở đây
                if (quantity <= 0)
                    return Json(new ApiResult(0, "Số lượng phải lớn hơn 0"));
                if (salePrice < 0)
                    return Json(new ApiResult(0, "Giá bán không hợp lệ!"));

                ShoppingCartService.UpdateCartItem(productId, quantity, salePrice);
                return Json(new ApiResult(1));
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, "Lỗi hệ thống: " + ex.Message));
            }
        }

        /// <summary>
        /// Loại bỏ một mặt hàng khỏi giỏ hàng.
        /// </summary>
        /// <param name="productId">Mã định danh của sản phẩm cần xóa.</param>
        /// <returns>Đối tượng JSON xác nhận thành công nếu là POST, hoặc View partial xác nhận xóa nếu là GET.</returns>
        public IActionResult DeleteCartItem(int productId = 0)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    ShoppingCartService.RemoveCartItem(productId);
                    return Json(new ApiResult(1));
                }
                var item = ShoppingCartService.GetCartItem(productId);
                return PartialView(item);
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, "Lỗi: " + ex.Message));
            }
        }

        /// <summary>
        /// Làm rỗng toàn bộ giỏ hàng.
        /// </summary>
        /// <returns>Đối tượng JSON xác nhận thành công nếu là POST, hoặc View partial xác nhận nếu là GET.</returns>
        public IActionResult ClearCart()
        {
            try
            {
                if (Request.Method == "POST")
                {
                    ShoppingCartService.ClearCart();
                    return Json(new ApiResult(1));
                }
                return PartialView();
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, "Lỗi: " + ex.Message));
            }
        }

        /// <summary>
        /// Xử lý tạo đơn hàng mới dựa trên dữ liệu hiện có trong giỏ hàng.
        /// </summary>
        /// <param name="customerID">Mã khách hàng.</param>
        /// <param name="province">Tỉnh/thành phố giao hàng.</param>
        /// <param name="address">Địa chỉ giao hàng chi tiết.</param>
        /// <returns>Đối tượng JSON (ApiResult) chứa ID đơn hàng mới được tạo (thành công) hoặc thông báo lỗi (thất bại).</returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrder(int customerID = 0, string province = "", string address = "")
        {
            try
            {
                var cart = ShoppingCartService.GetShoppingCart();
                if (cart.Count == 0)
                    return Json(new ApiResult(0, "Giỏ hàng trống!"));

                if (customerID <= 0)
                    return Json(new ApiResult(0, "Khách hàng không hợp lệ!"));

                int orderID = await SalesDataService.AddOrderAsync(customerID, province, address);

                foreach (var item in cart)
                {
                    await SalesDataService.AddDetailAsync(new OrderDetail()
                    {
                        OrderID = orderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    });
                }

                ShoppingCartService.ClearCart();
                return Json(new ApiResult(orderID));
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, "Lỗi tạo đơn hàng: " + ex.Message));
            }
        }


        #region XỬ LÝ TRẠNG THÁI ĐƠN HÀNG

        /// <summary>
        /// Duyệt (chấp nhận) đơn hàng đang ở trạng thái chờ.
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <returns>Chuyển hướng về trang Detail nếu POST thành công, hoặc hiển thị form xác nhận nếu là GET.</returns>
        public async Task<IActionResult> Accept(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    var userData = User.GetUserData();
                    if (userData == null || string.IsNullOrEmpty(userData.UserId))
                    {
                        TempData["Error"] = "Phiên đăng nhập không hợp lệ!";
                        return RedirectToAction("Detail", new { id = id });
                    }

                    int employeeID = Convert.ToInt32(userData.UserId);
                    await SalesDataService.AcceptOrderAsync(id, employeeID);
                    TempData["Message"] = "Đã duyệt và tiếp nhận đơn hàng!";
                    return RedirectToAction("Detail", new { id = id });
                }

                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null) return RedirectToAction("Index");
                return PartialView(order);
            }
            catch
            {
                TempData["Error"] = "Lỗi khi xử lý đơn hàng!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Chuyển đơn hàng cho người giao hàng (Shipper).
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <param name="shipperID">Mã định danh của người giao hàng được chọn.</param>
        /// <returns>Chuyển hướng về trang Detail nếu POST thành công, hoặc trả về View partial chọn shipper nếu là GET.</returns>
        public async Task<IActionResult> Shipping(int id, int shipperID = 0)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    if (shipperID <= 0)
                        return Json(new { success = false, message = "Vui lòng chọn người giao hàng" });

                    await SalesDataService.ShipOrderAsync(id, shipperID);
                    TempData["Message"] = "Đã chuyển đơn hàng cho người giao hàng!";
                    return RedirectToAction("Detail", new { id = id });
                }

                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null) return RedirectToAction("Index");
                return PartialView(order);
            }
            catch
            {
                TempData["Error"] = "Lỗi khi chuyển giao hàng!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Xác nhận đơn hàng đã giao thành công và hoàn tất.
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <returns>Chuyển hướng về trang Detail nếu POST thành công, hoặc hiển thị form xác nhận nếu là GET.</returns>
        public async Task<IActionResult> Finish(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await SalesDataService.CompleteOrderAsync(id);
                    TempData["Message"] = "Đơn hàng đã được xác nhận hoàn tất!";
                    return RedirectToAction("Detail", new { id = id });
                }

                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null) return RedirectToAction("Index");
                return PartialView(order);
            }
            catch
            {
                TempData["Error"] = "Lỗi khi hoàn tất đơn hàng!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Hủy bỏ một đơn hàng (khách hàng không lấy hoặc lý do khác).
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <returns>Chuyển hướng về trang Detail nếu POST thành công, hoặc hiển thị form xác nhận hủy nếu là GET.</returns>
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await SalesDataService.CancelOrderAsync(id);
                    TempData["Message"] = "Đã hủy đơn hàng thành công!";
                    return RedirectToAction("Detail", new { id = id });
                }

                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null) return RedirectToAction("Index");
                return PartialView(order);
            }
            catch
            {
                TempData["Error"] = "Lỗi khi hủy đơn hàng!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Từ chối một đơn hàng (thường do hệ thống hoặc nhân viên không thể đáp ứng).
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <returns>Chuyển hướng về trang Detail nếu POST thành công, hoặc hiển thị form xác nhận từ chối nếu là GET.</returns>
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    var userData = User.GetUserData();
                    if (userData == null || string.IsNullOrEmpty(userData.UserId))
                    {
                        TempData["Error"] = "Phiên đăng nhập không hợp lệ!";
                        return RedirectToAction("Detail", new { id = id });
                    }

                    int employeeID = Convert.ToInt32(userData.UserId);
                    await SalesDataService.RejectOrderAsync(id, employeeID);
                    TempData["Message"] = "Đã từ chối đơn hàng!";
                    return RedirectToAction("Detail", new { id = id });
                }

                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null) return RedirectToAction("Index");
                return PartialView(order);
            }
            catch
            {
                TempData["Error"] = "Lỗi khi từ chối đơn hàng!";
                return RedirectToAction("Index");
            }
        }

        #endregion

        /// <summary>
        /// Hiển thị thông tin chi tiết của một đơn hàng.
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <returns>View Detail chứa thông tin tổng quan của đơn hàng.</returns>
        [Authorize]
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null)
                {
                    return RedirectToAction("Index");
                }
                ViewBag.CanEdit = (order.Status == OrderStatusEnum.New);

                return View(order);
            }
            catch
            {
                TempData["Error"] = "Không thể tải chi tiết đơn hàng!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Trả về danh sách chi tiết các sản phẩm bên trong một đơn hàng.
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <returns>View partial chứa danh sách sản phẩm thuộc đơn hàng.</returns>
        public async Task<IActionResult> DetailProduct(int id)
        {
            try
            {
                var details = await SalesDataService.ListDetailsAsync(id);
                ViewBag.OrderID = id;
                return PartialView(details);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Lỗi tải chi tiết sản phẩm: {ex.Message}</div>");
            }
        }

        /// <summary>
        /// Hiển thị form cập nhật thông tin chi tiết (số lượng, giá) của một sản phẩm đã có trong đơn hàng.
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <param name="productId">Mã định danh của sản phẩm.</param>
        /// <returns>View partial chứa form cập nhật thông tin sản phẩm.</returns>
        public async Task<IActionResult> EditDetail(int id = 0, int productId = 0)
        {
            try
            {
                var details = await SalesDataService.ListDetailsAsync(id);
                var item = details.FirstOrDefault(m => m.ProductID == productId);
                if (item == null)
                {
                    return Content("<div class='alert alert-danger'>Mặt hàng này không còn tồn tại trong hệ thống.</div>");
                }

                ViewBag.OrderID = id;
                return PartialView(item);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Lỗi: {ex.Message}</div>");
            }
        }

        /// <summary>
        /// Xử lý cập nhật thông tin chi tiết của một sản phẩm trong đơn hàng.
        /// </summary>
        /// <param name="orderId">Mã định danh của đơn hàng.</param>
        /// <param name="productId">Mã định danh của sản phẩm.</param>
        /// <param name="quantity">Số lượng mới.</param>
        /// <param name="salePrice">Giá bán mới.</param>
        /// <returns>Đối tượng JSON (ApiResult) thông báo kết quả thao tác cập nhật.</returns>
        [HttpPost]
        public async Task<IActionResult> UpdateDetail(int orderId, int productId, int quantity, decimal salePrice)
        {
            try
            {
                // Đã gỡ bỏ cái if (Request.Method == "POST") thừa thãi
                if (quantity <= 0)
                    return Json(new ApiResult(0, "Số lượng phải lớn hơn 0"));

                if (salePrice < 0)
                    return Json(new ApiResult(0, "Giá bán không hợp lệ!"));

                var detailData = new OrderDetail()
                {
                    OrderID = orderId,
                    ProductID = productId,
                    Quantity = quantity,
                    SalePrice = salePrice
                };

                bool result = await SalesDataService.UpdateDetailAsync(detailData);

                if (result)
                {
                    return Json(new ApiResult(1));
                }
                else
                {
                    return Json(new ApiResult(0, "Không thể cập nhật dữ liệu vào cơ sở dữ liệu!"));
                }
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, "Lỗi hệ thống: " + ex.Message));
            }
        }

        /// <summary>
        /// Hiển thị màn hình xác nhận để xóa một sản phẩm khỏi chi tiết đơn hàng.
        /// </summary>
        /// <param name="id">Mã định danh của đơn hàng.</param>
        /// <param name="productId">Mã định danh của sản phẩm cần xóa.</param>
        /// <returns>View xác nhận xóa sản phẩm khỏi đơn hàng.</returns>
        [HttpGet]
        public async Task<IActionResult> DeleteDetail(int id = 0, int productId = 0)
        {
            try
            {
                var model = await SalesDataService.GetDetailAsync(id, productId);
                if (model == null)
                {
                    return Content("<div class='alert alert-danger'>Mặt hàng này không còn tồn tại!</div>");
                }

                return View(model);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Lỗi: {ex.Message}</div>");
            }
        }

        /// <summary>
        /// Xử lý xác nhận xóa một sản phẩm khỏi chi tiết đơn hàng.
        /// </summary>
        /// <param name="orderId">Mã định danh của đơn hàng.</param>
        /// <param name="productId">Mã định danh của sản phẩm.</param>
        /// <returns>Đối tượng JSON (ApiResult) thông báo kết quả thao tác xóa.</returns>
        [HttpPost]
        public async Task<IActionResult> DeleteDetailConfirm(int orderId, int productId)
        {
            try
            {
                bool result = await SalesDataService.DeleteDetailAsync(orderId, productId);
                if (result)
                    return Json(new ApiResult(1));

                return Json(new ApiResult(0, "Không thể xoá mặt hàng này!"));
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, "Lỗi hệ thống: " + ex.Message));
            }
        }
    }
}