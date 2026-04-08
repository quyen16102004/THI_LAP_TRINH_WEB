using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models;
using SV22T1020724.Models.Catalog;
using SV22T1020724.Models.Common;
using SV22T1020724.Models.Sales;
using System;
using System.Threading.Tasks;

namespace SV22T1020724.Admin.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        /// <summary>
        /// Hiển thị trang Dashboard với dữ liệu thống kê
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var model = new DashboardModel();

            try
            {
                // Tổng số khách hàng
                var customerData = await PartnerDataService.ListCustomersAsync(
                    new PaginationSearchInput
                    {
                        Page = 1,
                        PageSize = 1,
                        SearchValue = ""
                    });
                model.TotalCustomers = customerData.RowCount;

                // Tổng số sản phẩm
                var productData = await CatalogDataService.ListProductsAsync(
                    new ProductSearchInput
                    {
                        Page = 1,
                        PageSize = 1,
                        SearchValue = ""
                    });
                model.TotalProducts = productData.RowCount;

                // Tổng số đơn hàng
                var orderInput = new OrderSearchInput
                {
                    Page = 1,
                    PageSize = 1,
                    SearchValue = "",
                    Status = 0
                };

                var orderData = await SalesDataService.ListOrdersAsync(1, orderInput);
                model.TotalOrders = orderData.RowCount;

                // Đơn hàng chờ duyệt
                var pendingInput = new OrderSearchInput
                {
                    Page = 1,
                    PageSize = 5,
                    SearchValue = "",
                    Status = (OrderStatusEnum)1
                };

                var pendingOrderData = await SalesDataService.ListOrdersAsync(1, pendingInput);
                model.TotalPendingOrders = pendingOrderData.RowCount;
                model.PendingOrders = pendingOrderData.DataItems;

                return View(model);
            }
            catch (Exception)
            {
                // Nếu lỗi thì vẫn trả về view (tránh crash web)
                return View(model);
            }
        }
    }
}

