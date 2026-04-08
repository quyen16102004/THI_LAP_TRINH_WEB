using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.Admin.AppCodes;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Common;
using SV22T1020724.Models.Partner;

namespace SV22T1020724.Admin.Controllers
{
    /// <summary>
    /// Cung cấp các chức năng quản lý dữ liệu liên quan đến nhà cung cấp
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class SupplierController : Controller
    {
        private const string SUPPLIER_SEARCH = "SupplierSearchInput";

        /// <summary>
        /// Hiển thị giao diện danh sách nhà cung cấp, có khôi phục trạng thái tìm kiếm từ Session.
        /// </summary>
        /// <returns>View Index kèm theo model chứa thông tin tìm kiếm và phân trang.</returns>
        public IActionResult Index()
        {
            try
            {
                var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH);
                if (input == null)
                    input = new PaginationSearchInput
                    {
                        Page = 1,
                        PageSize = ApplicationContext.PageSize,
                        SearchValue = ""
                    };

                return View(input);
            }
            catch
            {
                return View(new PaginationSearchInput { Page = 1, PageSize = ApplicationContext.PageSize, SearchValue = "" });
            }
        }

        /// <summary>
        /// Tìm kiếm và trả về danh sách nhà cung cấp dựa trên điều kiện đầu vào.
        /// </summary>
        /// <param name="input">Model chứa thông tin phân trang và từ khóa tìm kiếm.</param>
        /// <returns>View partial chứa danh sách nhà cung cấp hoặc thông báo lỗi nếu có Exception.</returns>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            try
            {
                var result = await PartnerDataService.ListSuppliersAsync(input);
                ApplicationContext.SetSessionData(SUPPLIER_SEARCH, input);
                return View(result);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Có lỗi xảy ra khi tải dữ liệu: {ex.Message}</div>");
            }
        }

        /// <summary>
        /// Khởi tạo giao diện để bổ sung 1 nhà cung cấp mới.
        /// </summary>
        /// <returns>View Edit với model Supplier rỗng (SupplierID = 0).</returns>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp";
            var model = new Supplier()
            {
                SupplierID = 0,
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Hiển thị giao diện cập nhật thông tin của 1 nhà cung cấp hiện có.
        /// </summary>
        /// <param name="id">Mã định danh của nhà cung cấp cần cập nhật.</param>
        /// <returns>View Edit chứa thông tin nhà cung cấp, hoặc chuyển hướng về Index nếu có lỗi/không tìm thấy.</returns>
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewBag.Title = "Cập nhật thông tin nhà cung cấp";
                var model = await PartnerDataService.GetSupplierAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                return View(model);
            }
            catch
            {
                TempData["Error"] = "Lỗi hệ thống: Không thể lấy thông tin nhà cung cấp lúc này!";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Xử lý lưu dữ liệu (Thêm mới nếu SupplierID = 0, hoặc Cập nhật nếu SupplierID > 0).
        /// Bao gồm cả kiểm tra tính hợp lệ và trùng lặp của Email.
        /// </summary>
        /// <param name="data">Dữ liệu thông tin nhà cung cấp từ form.</param>
        /// <returns>Chuyển hướng về trang Index nếu lưu thành công, hoặc trả lại View Edit kèm thông báo lỗi nếu dữ liệu không hợp lệ.</returns>
        [HttpPost]
        public async Task<IActionResult> SaveData(Supplier data)
        {
            try
            {
                ViewBag.Title = data.SupplierID == 0 ? "Bổ sung nhà cung cấp" : "Cập nhật nhà cung cấp";

                if (string.IsNullOrWhiteSpace(data.SupplierName))
                    ModelState.AddModelError(nameof(data.SupplierName), "Tên nhà cung cấp không được để trống");

                if (string.IsNullOrWhiteSpace(data.Email))
                {
                    ModelState.AddModelError(nameof(data.Email), "Email nhà cung cấp không được để trống");
                }
                else
                {
                    bool isValidEmail = await PartnerDataService.ValidateSupplierEmailAsync(data.Email, data.SupplierID);
                    if (!isValidEmail)
                    {
                        ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng cho một nhà cung cấp khác");
                    }
                }

                if (string.IsNullOrWhiteSpace(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh/thành phố");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                if (string.IsNullOrWhiteSpace(data.ContactName)) data.ContactName = data.SupplierName;
                if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
                if (string.IsNullOrEmpty(data.Address)) data.Address = "";

                if (data.SupplierID == 0)
                {
                    await PartnerDataService.AddSupplierAsync(data);
                    TempData["Message"] = "Bổ sung nhà cung cấp mới thành công!";
                }
                else
                {
                    await PartnerDataService.UpdateSupplierAsync(data);
                    TempData["Message"] = "Cập nhật thông tin nhà cung cấp thành công!";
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
        /// Xóa 1 nhà cung cấp khỏi cơ sở dữ liệu (chỉ thực hiện khi request là POST).
        /// Có kiểm tra ràng buộc xem nhà cung cấp đã có sản phẩm trong hệ thống chưa.
        /// </summary>
        /// <param name="id">Mã định danh của nhà cung cấp cần xóa.</param>
        /// <returns>Chuyển hướng về trang Index nếu xóa thành công, hoặc hiển thị form xác nhận xóa nếu là GET.</returns>
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await PartnerDataService.DeleteSupplierAsync(id);
                    TempData["Message"] = "Xóa nhà cung cấp thành công!";
                    return RedirectToAction("Index");
                }

                var model = await PartnerDataService.GetSupplierAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                ViewBag.CanDelete = !await PartnerDataService.IsUsedSupplierAsync(id);

                return View(model);
            }
            catch
            {
                TempData["Error"] = "Không thể thực hiện xóa. Nhà cung cấp này đang cung cấp sản phẩm cho hệ thống!";
                return RedirectToAction("Index");
            }
        }
    }
}