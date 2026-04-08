using Microsoft.AspNetCore.Mvc;
using SV22T1020724.Admin.AppCodes;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Catalog;
using System.Threading.Tasks;
using SV22T1020724.Models.Common;

namespace SV22T1020724.Shop.Controllers
{
    /// <summary>
    /// Quản lý hiển thị và tìm kiếm các mặt hàng cho khách mua
    /// </summary>
    public class ProductController : Controller
    {
        private const string PRODUCT_SEARCH = "ProductSearchInput";

        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            // nếu chưa có giá trị thì set default
            if (input.PageSize == 0) input.PageSize = 10;
            if (input.Page == 0) input.Page = 1;

            var result = await CatalogDataService.ListProductsAsync(input);

            var categories = await CatalogDataService.ListCategoriesAsync(
                new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = 100,
                    SearchValue = ""
                });

            ViewBag.Products = result.DataItems;
            ViewBag.RowCount = result.RowCount;
            ViewBag.PageSize = input.PageSize;
            ViewBag.Page = input.Page;
            ViewBag.Categories = categories.DataItems;

            return View(input); // ✅ CHỖ NÀY MỚI ĐÚNG
        }

        /// <summary>
        /// Tìm kiếm phân trang và lọc mặt hàng (Theo từ khóa, loại hàng, khoảng giá)
        /// Đã chuyển từ HomeController sang đây.
        /// </summary>
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(PRODUCT_SEARCH, input);
            return View(result);
        }

        /// <summary>
        /// Xem chi tiết của một sản phẩm (hiển thị mô tả, thuộc tính, ảnh)
        /// </summary>
        /// <param name="id">Mã sản phẩm</param>
        // Admin/Controllers/ProductController.cs
        public async Task<IActionResult> Details(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
                return RedirectToAction("Index");

            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);

            var category = await CatalogDataService.GetCategoryAsync(product.CategoryID ?? 0);
            ViewBag.Category = category.CategoryName ?? "Không xác định";

            var supplier = await PartnerDataService.GetSupplierAsync(product.SupplierID ?? 0);
            ViewBag.Supplier = supplier.SupplierName ?? "Không xác định";

            var relatedSearchInput = new ProductSearchInput()
            {
                Page = 1,
                PageSize = 5,
                CategoryID = category.CategoryID
            };
            var relatedResult = await CatalogDataService.ListProductsAsync(relatedSearchInput);
            ViewBag.RelatedProducts = relatedResult.DataItems.Where(p => p.ProductID != id).Take(4).ToList();

            return View(product);
        }
        /// <summary>
        /// Hiển thị danh sách mặt hàng theo loại hàng (đã chuyển từ HomeController sang đây)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Category(int id)
        {
            int pageSize = 10;
            var input = new ProductSearchInput()
            {
                CategoryID = id,
                Page = 1,
                PageSize = pageSize,
                SearchValue = ""
            };

            var data = await CatalogDataService.ListProductsAsync(input);

            ViewBag.CurrentCategory = id;
            ViewBag.PageSize = pageSize;
            ViewBag.RowCount = data.RowCount;

            return View("Category", data.DataItems);
        }
    }
}