using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020724.Admin.AppCodes;
using SV22T1020724.BusinessLayers;
using SV22T1020724.Models.Partner;
using SV22T1020724.Models.Security;
using SV22T1020724.Shop;
using System.Threading.Tasks;

namespace SV22T1020724.Admin.Controllers
{
    [Authorize]
    /// <summary>
    /// Quản lý tài khoản khách hàng (Đăng nhập, đăng ký, hồ sơ, đổi mật khẩu)
    /// </summary>
    public class UserController : Controller
    {
        /// <summary>
        /// Hiển thị giao diện đăng nhập
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return Redirect("/");
            }
            return View();
        }

        /// <summary>
        /// Xử lý dữ liệu đăng nhập từ form gửi lên
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            try
            {
                ViewBag.Username = username;

                if (string.IsNullOrWhiteSpace(username))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập địa chỉ Email.");
                    return View();
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập Mật khẩu.");
                    return View();
                }

                var hashedPassword = CryptHelper.HashMD5(password);

                var userAccount = await SecurityDataService.AuthorizeCustomerAsync(username, hashedPassword);

                if (userAccount == null)
                {
                    ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không chính xác.");
                    return View();
                }

                var userData = new WebUserData
                {
                    UserId = userAccount.UserId,
                    UserName = userAccount.UserName,
                    DisplayName = userAccount.DisplayName,
                    Email = userAccount.Email,
                    Photo = userAccount.Photo,
                    Roles = userAccount.RoleNames?.Split(',').ToList() ?? new List<string>()
                };

                var principal = userData.CreatePrincipal();

                await HttpContext.SignInAsync("CustomerCookie", principal);

                return Redirect("/");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Lỗi hệ thống: " + ex.Message);
                return View();
            }
        }

        /// <summary>
        /// Hiển thị giao diện đăng ký tài khoản
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// Xử lý dữ liệu đăng ký từ form gửi lên
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(Customer data, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.Email))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ Email");
                    return View(data);
                }
                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập mật khẩu xác nhận.");
                    return View(data);
                }
                if (string.IsNullOrWhiteSpace(data.CustomerName))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập tên khách hàng.");
                    return View(data);
                }
                if (string.IsNullOrWhiteSpace(data.Password))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập mật khẩu.");
                    return View(data);
                }

                if (string.IsNullOrWhiteSpace(data.ContactName)) data.ContactName = data.CustomerName;
                if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
                if (string.IsNullOrEmpty(data.Address)) data.Address = "";

                if (data.Password != confirmPassword)
                {
                    ModelState.AddModelError("Error", "Mật khẩu xác nhận không khớp.");
                    return View(data);
                }

                if (!await PartnerDataService.ValidatelCustomerEmailAsync(data.Email))
                {
                    ModelState.AddModelError("Error", "Email này đã được sử dụng. Vui lòng chọn email khác.");
                    return View(data);
                }

                data.Password = CryptHelper.HashMD5(data.Password);

                data.IsLocked = false;

                await PartnerDataService.AddCustomerAsync(data);

                return RedirectToAction("Login", "User");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Lỗi DB: " + ex.Message);

                return View(data);
            }
        }

        /// <summary>
        /// Xóa session và đăng xuất khỏi hệ thống
        /// </summary>
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();

            await HttpContext.SignOutAsync("CustomerCookie");
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Hiển thị giao diện cập nhật hồ sơ cá nhân
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userIdString = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;

            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int customerId))
            {
                return RedirectToAction("Login");
            }

            // 2. Truy vấn dữ liệu từ DB
            var customer = await PartnerDataService.GetCustomerAsync(customerId);
            if (customer == null)
            {
                return RedirectToAction("Login");
            }
            return View(customer);
        }
        /// <summary>
        /// Xử lý cập nhật thông tin cá nhân
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(Customer data)
        {
            try
            {
                var currentUserId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
                if (currentUserId != data.CustomerID.ToString())
                {
                    return RedirectToAction("Login");
                }

                if (string.IsNullOrWhiteSpace(data.ContactName)) data.ContactName = data.CustomerName;
                if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
                if (string.IsNullOrEmpty(data.Address)) data.Address = "";

                bool result = await PartnerDataService.UpdateCustomerAsync(data);

                if (result)
                {
                    TempData["SuccessMessage"] = "Cập nhật hồ sơ cá nhân thành công!";

                    // 1. Lấy lại quyền (Roles) đang có trong Cookie cũ để không bị mất
                    var currentRoles = User.Claims.FirstOrDefault(c => c.Type == "RoleNames")?.Value ?? "";
                    var userData = new WebUserData
                    {
                        UserId = data.CustomerID.ToString(),
                        UserName = data.Email,
                        DisplayName = data.CustomerName,
                        Email = data.Email,
                        Photo = "nophoto.png",
                        Roles = currentRoles.Split(',').ToList()
                    };

                    // 3. Ghi đè Cookie cũ bằng Cookie mới (Cấp lại thẻ)
                    await HttpContext.SignInAsync(userData.CreatePrincipal());
                }
                else
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra, không thể lưu thay đổi.";
                }

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
                return RedirectToAction("Profile");
            }
        }

        /// <summary>
        /// Hiển thị giao diện thay đổi mật khẩu
        /// </summary>
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            // Truyền một model rỗng sang View để form không bị lỗi Null
            return View(new ChangePassword());
        }

        /// <summary>
        /// Xử lý đổi mật khẩu
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePassword data)
        {
            try
            {
                // 1. Kiểm tra rỗng
                if (string.IsNullOrWhiteSpace(data.oldPassword) ||
                    string.IsNullOrWhiteSpace(data.newPassword) ||
                    string.IsNullOrWhiteSpace(data.confirmPassword))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ các trường mật khẩu.");
                    return View(data);
                }

                // 2. Kiểm tra mật khẩu mới và xác nhận phải khớp nhau
                if (data.newPassword != data.confirmPassword)
                {
                    ModelState.AddModelError("Error", "Mật khẩu xác nhận không khớp với mật khẩu mới.");
                    return View(data);
                }

                // 3. Lấy tên đăng nhập (Email) của người dùng hiện tại từ Cookie
                // Lưu ý: Đảm bảo lúc Khách hàng Login, ông cháu đã set ClaimTypes.Name là Email nhé
                var userData = User.GetUserData();

                // Nếu không có dữ liệu hoặc mất session thì đá về trang Login
                if (userData == null || string.IsNullOrEmpty(userData.UserName))
                {
                    return RedirectToAction("Login");
                }

                string userName = userData.UserName;

                // 4. Kiểm tra mật khẩu cũ có đúng không
                string hashedOldPassword = CryptHelper.HashMD5(data.oldPassword);
                var checkUser = await SecurityDataService.AuthorizeCustomerAsync(userName, hashedOldPassword);

                if (checkUser == null)
                {
                    ModelState.AddModelError("Error", "Mật khẩu hiện tại không chính xác.");
                    return View(data);
                }

                // 5. Nếu mọi thứ OK, tiến hành mã hóa mật khẩu MỚI và lưu xuống Database
                string hashedNewPassword = CryptHelper.HashMD5(data.newPassword);
                bool isSuccess = await SecurityDataService.ChangePasswordCustomerAsync(userName, hashedNewPassword);

                if (isSuccess)
                {
                    TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Bạn có thể sử dụng mật khẩu mới cho lần đăng nhập sau.";
                    return RedirectToAction("ChangePassword");
                }

                ModelState.AddModelError("Error", "Lỗi hệ thống: Không thể cập nhật mật khẩu lúc này.");
                return View(data);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Lỗi xử lý: " + ex.Message);
                return View(data);
            }
        }
        [HttpGet]
        [AllowAnonymous]
        ///<summary>
        ///Hiển thị giao diện quên mật khẩu (Forgot Password)
        ///</summary>
        public IActionResult ForgotPassword()
        {
            return View();
        }
        /// <summary>
        /// Xử lý quên mật khẩu (reset mật khẩu mới)
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(string email, string newPassword, string confirmPassword)
        {
            try
            {
                ViewBag.Email = email;

                // 1. Validate
                if (string.IsNullOrWhiteSpace(email))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập email.");
                    return View();
                }

                if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ mật khẩu.");
                    return View();
                }

                if (newPassword != confirmPassword)
                {
                    ModelState.AddModelError("Error", "Mật khẩu xác nhận không khớp.");
                    return View();
                }

                // 2. Check email tồn tại
                var customer = await PartnerDataService.GetCustomerByEmailAsync(email);
                if (customer == null)
                {
                    ModelState.AddModelError("Error", "Email không tồn tại trong hệ thống.");
                    return View();
                }

                // 3. Hash mật khẩu mới
                string hashedPassword = CryptHelper.HashMD5(newPassword);

                // 4. Update mật khẩu
                bool result = await SecurityDataService.ChangePasswordCustomerAsync(email, hashedPassword);

                if (result)
                {
                    TempData["SuccessMessage"] = "Đặt lại mật khẩu thành công! Về đăng nhập đi 😏";
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError("Error", "Không thể cập nhật mật khẩu.");
                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Lỗi hệ thống: " + ex.Message);
                return View();
            }
        }
    }
}