using Microsoft.AspNetCore.Mvc;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Catalog;

namespace SV22T1020724.Web.Controllers
{
    public class DashboardController : Controller
    {
        public async Task<IActionResult> Index(int categoryId = 0, string searchValue = "", int page = 1)
        {
            int pageSize = 10;

            var input = new ProductSearchInput()
            {
                CategoryID = categoryId,
                SearchValue = searchValue,
                Page = page,
                PageSize = pageSize
            };

            var data = await CatalogDataService.ListProductsAsync(input);
            var products = data?.DataItems ?? new List<Product>();

            ViewBag.SearchValue = searchValue;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.RowCount = data?.RowCount ?? 0;

            return View(products);
        }
    }
}