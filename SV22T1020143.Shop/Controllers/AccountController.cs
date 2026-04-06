using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020143.Admin;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Partner;
using SV22T1020143.Shop.Models;

namespace SV22T1020143.Shop.Controllers
{
    // CÁCH NÀY GIÚP HỆ THỐNG PHÂN BIỆT ĐƯỢC ĐÂY LÀ TRANG ACCOUNT CỦA SHOP
    [Route("Account/[action]")]
    public class AccountController : Controller
    {
        private const string CART_SESSION_KEY = "ShoppingCart";

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        //dùng để kiểm tra dữ liệu người dùng nhập từ form đăng ký có hợp lệ hay không 
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kiểm tra email đã tồn tại chưa
            bool emailExists = !(await PartnerDataService.ValidateCustomerEmailAsync(model.Email, 0));
            if (emailExists)
            {
                ModelState.AddModelError("Email", "Email này đã được đăng ký");
                return View(model);
            }

            // Tạo khách hàng mới
            var customer = new Customer
            {
                CustomerName = model.CustomerName,
                ContactName = string.IsNullOrEmpty(model.ContactName) ? model.CustomerName : model.ContactName,
                Email = model.Email,
                Phone = model.Phone ?? "",
                Address = model.Address ?? "",
                Province = model.Province ?? "",
                IsLocked = false
            };
            //bước kiểm tra xem việc lưu khách hàng vào database có thành công hay không
            int customerId = await PartnerDataService.AddCustomerAsync(customer);
            if (customerId <= 0)
            {
                ModelState.AddModelError("", "Đăng ký thất bại, vui lòng thử lại sau");
                return View(model);
            }

            // Đổi mật khẩu mặc định (AddCustomerAsync không set password)
            // Sử dụng customer.Email thay vì model.Email để đảm bảo cùng email đã được dùng trong AddCustomerAsync
            bool passwordChanged = await PartnerDataService.ChangeCustomerPasswordAsync(customer.Email, model.Password);
            if (!passwordChanged)
            {
                ModelState.AddModelError("", "Đăng ký thất bại: Không thể cập nhật mật khẩu");
                return View(model);
            }

            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        // kiểm tra người dùng đã nhập đủ thông tin đăng nhập hay chưa trước khi xử lý login.
        public async Task<IActionResult> Login(string userName, string password, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            // Xác thực tài khoản customer
            var userAccount = await SecurityDataService.AuthorizeAsync(userName, password);

            if (userAccount == null || !userAccount.RoleNames.Contains("customer"))
            {
                ViewBag.Error = "Email hoặc mật khẩu không đúng";
                return View();
            }

            // Tạo thông tin đăng nhập
            var webUserData = new WebUserData
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = new List<string> { "customer" }
            };
            // đăng nhập cho user (tạo session/cookie login).ghi nhớ

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                webUserData.CreatePrincipal(),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                });

            // Chuyển giỏ hàng từ session sang database nếu cần
           

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "ShopHome");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            // Xóa giỏ hàng trong session
            HttpContext.Session.Remove(CART_SESSION_KEY);
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "ShopHome");
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = User.GetUserData();
            if (user == null) return RedirectToAction("Login");

            int customerId = int.Parse(user.UserId ?? "0");
            var customer = await PartnerDataService.GetCustomerAsync(customerId);
            if (customer == null) return RedirectToAction("Login");

            var model = new UpdateProfileViewModel
            {
                CustomerID = customer.CustomerID,
                CustomerName = customer.CustomerName,
                ContactName = customer.ContactName,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                Province = customer.Province
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Profile(UpdateProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = User.GetUserData();
            if (user == null) return RedirectToAction("Login");

            int customerId = int.Parse(user.UserId ?? "0");

            // Kiểm tra email trùng (trừ chính mình)
            bool isValidEmail = await PartnerDataService.ValidateCustomerEmailAsync(model.Email, customerId);
            if (!isValidEmail)
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng bởi tài khoản khác");
                return View(model);
            }

            var customer = new Customer
            {
                CustomerID = customerId,
                CustomerName = model.CustomerName,
                ContactName = model.ContactName,
                Email = model.Email,
                Phone = model.Phone ?? "",
                Address = model.Address ?? "",
                Province = model.Province ?? "",
                IsLocked = false
            };

            bool result = await PartnerDataService.UpdateCustomerAsync(customer);
            if (!result)
            {
                ModelState.AddModelError("", "Cập nhật thông tin thất bại");
                return View(model);
            }

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Profile");
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = User.GetUserData();
            if (user == null) return RedirectToAction("Login");

            // Kiểm tra mật khẩu cũ
            bool isValid = await PartnerDataService.VerifyCustomerPasswordAsync(user.UserName!, model.OldPassword);
            if (!isValid)
            {
                ModelState.AddModelError("OldPassword", "Mật khẩu cũ không đúng");
                return View(model);
            }

            // Đổi mật khẩu
            bool result = await PartnerDataService.ChangeCustomerPasswordAsync(user.UserName!, model.NewPassword);
            if (!result)
            {
                ModelState.AddModelError("", "Đổi mật khẩu thất bại");
                return View(model);
            }

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}