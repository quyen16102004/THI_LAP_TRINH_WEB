using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.Admin.AppCodes;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Security;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SV22T1020724.Admin.Controllers
{
    [Authorize]
    /// <summary>
    /// Controller quản lý các nghiệp vụ liên quan đến tài khoản: Đăng nhập, đăng xuất, đổi mật khẩu và xử lý quyền truy cập.
    /// </summary>
    public class AccountController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        /// <summary>
        /// Hiển thị giao diện trang đăng nhập.
        /// </summary>
        /// <returns>View trang đăng nhập.</returns>
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        /// <summary>
        /// Xử lý quá trình xác thực và đăng nhập của người dùng.
        /// </summary>
        /// <param name="username">Tên đăng nhập do người dùng nhập vào.</param>
        /// <param name="password">Mật khẩu do người dùng nhập vào.</param>
        /// <returns>Chuyển hướng đến trang chủ nếu thành công, trả về View kèm thông báo lỗi nếu thất bại.</returns>
        public async Task<IActionResult> Login(string username, string password)
        {
            try
            {
                ViewBag.Username = username;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu");
                    return View();
                }

                var userAccount = await SecurityDataService.AuthorizeEmployeeAsync(username, password);

                if (userAccount == null)
                {
                    ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng");
                    return View();
                }

                var userData = new WebUserData
                {
                    UserId = userAccount.UserId,
                    UserName = userAccount.UserName,
                    DisplayName = userAccount.DisplayName,
                    Email = userAccount.Email,
                    Photo = userAccount.Photo,
                    Roles = string.IsNullOrEmpty(userAccount.RoleNames)
                        ? new System.Collections.Generic.List<string>()
                        : userAccount.RoleNames.Split(',').Select(r => r.Trim()).ToList()
                };

                var principal = userData.CreatePrincipal();
                await HttpContext.SignInAsync(principal);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Hệ thống đang bảo trì hoặc mất kết nối. Vui lòng thử lại sau! " + ex.Message);
                return View();
            }
        }

        /// <summary>
        /// Xử lý yêu cầu đăng xuất tài khoản, xóa phiên làm việc và cookie chứng thực.
        /// </summary>
        /// <returns>Chuyển hướng người dùng về lại trang đăng nhập.</returns>
        public async Task<IActionResult> Logout()
        {
            try
            {
                HttpContext.Session.Clear();
                await HttpContext.SignOutAsync();
                return RedirectToAction("Login");
            }
            catch
            {
                return RedirectToAction("Login");
            }
        }

        /// <summary>
        /// Hiển thị giao diện trang đổi mật khẩu cho người dùng hiện tại.
        /// </summary>
        /// <returns>View trang đổi mật khẩu với model ChangePassword được khởi tạo.</returns>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePassword());
        }

        /// <summary>
        /// Xử lý logic đổi mật khẩu: kiểm tra mật khẩu cũ, đối chiếu mật khẩu mới và lưu cập nhật vào CSDL.
        /// </summary>
        /// <param name="data">Model chứa dữ liệu mật khẩu cũ, mật khẩu mới và xác nhận mật khẩu.</param>
        /// <returns>Chuyển hướng về trang chủ nếu thành công, trả về View kèm thông báo lỗi nếu thất bại hoặc dữ liệu không hợp lệ.</returns>
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePassword data)
        {
            try
            {
                var userData = User.GetUserData();
                if (userData == null) return RedirectToAction("Login");

                if (string.IsNullOrWhiteSpace(data.oldPassword) ||
                    string.IsNullOrWhiteSpace(data.newPassword) ||
                    string.IsNullOrWhiteSpace(data.confirmPassword))
                {
                    ModelState.AddModelError("", "Vui lòng nhập đầy đủ các trường thông tin!");
                    return View(data);
                }

                if (data.newPassword != data.confirmPassword)
                {
                    ModelState.AddModelError("", "Mật khẩu mới và xác nhận mật khẩu không khớp!");
                    return View(data);
                }

                // Verify password trước
                var userAccount = await SecurityDataService.AuthorizeEmployeeAsync(userData.UserName, data.oldPassword);
                if (userAccount == null)
                {
                    ModelState.AddModelError("", "Mật khẩu cũ không chính xác!");
                    return View(data);
                }

                bool result = await SecurityDataService.ChangePasswordEmployeeAsync(userData.UserName, data.newPassword);

                if (result)
                {
                    TempData["Message"] = "Đổi mật khẩu thành công!";
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Lỗi hệ thống, không thể đổi mật khẩu lúc này!");
                return View(data);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã có lỗi xảy ra trong quá trình xử lý: " + ex.Message);
                return View(data);
            }
        }
    }
}