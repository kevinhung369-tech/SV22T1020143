using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020143.Admin;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Sales;
using SV22T1020143.Shop.Models;
using System.Text.Json;

namespace SV22T1020143.Shop.Controllers
{
    public class CartController : Controller
    {
        private const string CART_SESSION_KEY = "ShoppingCart";

        private List<CartItem> GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString(CART_SESSION_KEY);
            return string.IsNullOrEmpty(cartJson) ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCartToSession(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CART_SESSION_KEY, JsonSerializer.Serialize(cart));
        }

        public IActionResult Index() => View(GetCartFromSession());

        // HÀM MỚI THÊM VÀO ĐỂ XỬ LÝ XÓA NHIỀU MỤC
        [HttpPost]
        public IActionResult RemoveMultiple(List<int> productIds)
        {
            if (productIds == null || productIds.Count == 0)
                return Json(new { success = false, message = "Không có gì để xóa" });

            var cart = GetCartFromSession();
            cart.RemoveAll(x => productIds.Contains(x.ProductID));

            SaveCartToSession(cart);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            if (quantity <= 0) quantity = 1;
            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null) return Json(new { success = false, message = "Sản phẩm không tồn tại" });

            var cart = GetCartFromSession();
            var existingItem = cart.FirstOrDefault(x => x.ProductID == productId);

            if (existingItem != null) existingItem.Quantity += quantity;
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

        [HttpPost]
        public IActionResult UpdateCart(int productId, int quantity)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item != null)
            {
                if (quantity <= 0) cart.Remove(item);
                else item.Quantity = quantity;
                SaveCartToSession(cart);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item != null) { cart.Remove(item); SaveCartToSession(cart); }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CART_SESSION_KEY);
            return RedirectToAction("Index");
        }

        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartFromSession();
            if (cart.Count == 0) return RedirectToAction("Index");
            return View(cart);
        }
    }
}