
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020143.Admin;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Sales;
using SV22T1020143.Shop.Models;
using System.Text.Json;

namespace SV22T1020143.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý giỏ hàng và xử lý đặt hàng
    /// Bao gồm: thêm, sửa, xóa sản phẩm và thanh toán
    /// </summary>
    public class CartController : Controller
    {
        /// <summary>
        /// Key dùng để lưu giỏ hàng trong Session
        /// </summary>
        private const string CART_SESSION_KEY = "ShoppingCart";

        /// <summary>
        /// Lấy danh sách sản phẩm trong giỏ hàng từ Session
        /// Nếu chưa có dữ liệu thì trả về danh sách rỗng
        /// </summary>
        private List<CartItem> GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString(CART_SESSION_KEY);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        /// <summary>
        /// Lưu giỏ hàng vào Session dưới dạng JSON
        /// </summary>
        private void SaveCartToSession(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CART_SESSION_KEY, cartJson);
        }

        /// <summary>
        /// Hiển thị danh sách sản phẩm trong giỏ hàng
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng
        /// Nếu sản phẩm đã tồn tại thì tăng số lượng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            if (quantity <= 0) quantity = 1;

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null)
            {
                return Json(new { success = false, message = "Sản phẩm không tồn tại" });
            }

            var cart = GetCartFromSession();
            var existingItem = cart.FirstOrDefault(x => x.ProductID == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Photo = string.IsNullOrEmpty(product.Photo) ? "nophoto.png" : product.Photo,
                    Unit = product.Unit,
                    Quantity = quantity,
                    SalePrice = product.Price
                });
            }

            SaveCartToSession(cart);
            return Json(new { success = true, cartCount = cart.Sum(x => x.Quantity) });
        }

        /// <summary>
        /// Cập nhật số lượng sản phẩm trong giỏ hàng
        /// Nếu số lượng <= 0 thì xóa sản phẩm
        /// </summary>
        [HttpPost]
        public IActionResult UpdateCart(int productId, int quantity)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);

            if (item != null)
            {
                if (quantity <= 0)
                    cart.Remove(item);
                else
                    item.Quantity = quantity;

                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa một sản phẩm khỏi giỏ hàng
        /// </summary>
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa toàn bộ giỏ hàng khỏi Session
        /// </summary>
        [HttpPost]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CART_SESSION_KEY);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Hiển thị trang thanh toán (yêu cầu đăng nhập)
        /// Nếu giỏ hàng rỗng thì chuyển về trang giỏ hàng
        /// </summary>
        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartFromSession();
            if (cart.Count == 0) return RedirectToAction("Index");

            return View(cart);
        }

        /// <summary>
        /// Xử lý đặt hàng:
        /// - Kiểm tra dữ liệu nhập
        /// - Tạo đơn hàng trong database
        /// - Xóa giỏ hàng nếu thành công
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Checkout(string deliveryProvince, string deliveryAddress)
        {
            var cart = GetCartFromSession();
            if (cart.Count == 0) return RedirectToAction("Index");

            if (string.IsNullOrWhiteSpace(deliveryProvince) || string.IsNullOrWhiteSpace(deliveryAddress))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin giao hàng";
                return RedirectToAction("Checkout");
            }

            var userData = User.GetUserData();
            int customerId = int.Parse(userData?.UserId ?? "0");

            var orderDetails = cart.Select(item => new OrderDetailViewInfo
            {
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                SalePrice = item.SalePrice
            }).ToList();

            int orderId = await SalesDataService.AddOrderAsync(customerId, deliveryProvince, deliveryAddress, orderDetails);

            if (orderId > 0)
            {
                HttpContext.Session.Remove(CART_SESSION_KEY);
                return RedirectToAction("Success", new { orderId });
            }

            TempData["Error"] = "Đặt hàng thất bại, vui lòng thử lại";
            return RedirectToAction("Checkout");
        }

        /// <summary>
        /// Hiển thị trang đặt hàng thành công
        /// </summary>
        [Authorize]
        [HttpGet]
        public IActionResult Success(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}

