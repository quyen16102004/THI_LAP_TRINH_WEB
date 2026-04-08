using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Catalog;
using SV22T1020724.Models.Common;
using SV22T1020724.Admin;
using System;
using System.Threading.Tasks;
using SV22T1020724.Admin.AppCodes;

namespace SV22T1020724.Admin.Controllers
{
    /// <summary>
    /// Controller cung cấp các chức năng quản lý dữ liệu liên quan đến loại hàng (Category).
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.Sales}")]
    public class CategoryController : Controller
    {
        private const string CATEGORY_SEARCH = "CategorySearchInput";

        /// <summary>
        /// Giao diện trang chủ quản lý loại hàng. Khôi phục trạng thái tìm kiếm từ Session nếu có.
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CATEGORY_SEARCH);
            if (input == null)
                input = new PaginationSearchInput
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };

            return View(input);
        }

        /// <summary>
        /// Tìm kiếm và trả về danh sách loại hàng dựa trên điều kiện đầu vào (từ khóa, phân trang).
        ///</summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            try
            {
                var result = await CatalogDataService.ListCategoriesAsync(input);
                ApplicationContext.SetSessionData(CATEGORY_SEARCH, input);
                return View(result);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Có lỗi xảy ra khi tải dữ liệu: {ex.Message}</div>");
            }
        }

        /// <summary>
        /// Khởi tạo giao diện để thêm mới 1 loại hàng.
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Loại hàng";
            var model = new Category()
            {
                CategoryID = 0,
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của 1 loại hàng và hiển thị trên giao diện cập nhật.
        /// </summary>

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewBag.Title = "Cập nhật Loại hàng";
                var model = await CatalogDataService.GetCategoryAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                return View(model);
            }
            catch
            {
                TempData["Error"] = "Lỗi hệ thống: Không thể lấy thông tin loại hàng lúc này!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của dữ liệu form và tiến hành lưu (Thêm mới hoặc Cập nhật) vào CSDL.
        /// </summary>
    
        [HttpPost]
        public async Task<IActionResult> SaveData(Category data)
        {
            try
            {
                ViewBag.Title = data.CategoryID == 0 ? "Bổ sung loại hàng" : "Cập nhật loại hàng";

                if (string.IsNullOrWhiteSpace(data.CategoryName))
                    ModelState.AddModelError(nameof(data.CategoryName), "Tên loại hàng không được để trống");

                if (string.IsNullOrWhiteSpace(data.Description))
                    ModelState.AddModelError(nameof(data.Description), "Vui lòng nhập mô tả loại hàng");

                // Nếu dữ liệu không hợp lệ thì trả lại cho View để nhập lại
                if (!ModelState.IsValid)
                    return View("Edit", data);

                // Lưu dữ liệu vào CSDL
                if (data.CategoryID == 0)
                {
                    await CatalogDataService.AddCategoryAsync(data);
                    TempData["Message"] = "Bổ sung loại hàng mới thành công!";
                }
                else
                {
                    await CatalogDataService.UpdateCategoryAsync(data);
                    TempData["Message"] = "Cập nhật thông tin loại hàng thành công!";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi lưu dữ liệu. Vui lòng thử lại sau.");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xử lý logic xóa 1 loại hàng. Bao gồm hiển thị màn hình xác nhận (GET) và thực thi xóa (POST).
        /// </summary>

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await CatalogDataService.DeleteCategoryAsync(id);
                    TempData["Message"] = "Xóa loại hàng thành công!";
                    return RedirectToAction("Index");
                }

                var model = await CatalogDataService.GetCategoryAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                ViewBag.CanDelete = !await CatalogDataService.IsUsedCategoryAsync(id);

                return View(model);
            }
            catch
            {
                TempData["Error"] = "Không thể thực hiện xóa. Loại hàng này có thể đang ràng buộc với mặt hàng nào đó!";
                return RedirectToAction("Index");
            }
        }
    }
}