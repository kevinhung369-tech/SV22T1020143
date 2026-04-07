using Microsoft.AspNetCore.Mvc;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Catalog;
using SV22T1020143.Models.Common;

namespace SV22T1020143.Shop.Controllers
{
    /// <summary>
    /// Controller xử lý trang chủ của Shop
    /// </summary>
    public class ShopHomeController : Controller
    {
        /// <summary>
        /// Hiển thị trang chủ: Lấy cả Danh mục và Sản phẩm nổi bật
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // 1. Lấy danh sách sản phẩm nổi bật (Lấy 8 cái để hiện lên lưới)
            var productInput = new ProductSearchInput
            {
                Page = 1,
                PageSize = 8,
                SearchValue = "",
                CategoryID = 0,
                SupplierID = 0,
                MinPrice = null,
                MaxPrice = null
            };
            var featuredProducts = await CatalogDataService.ListProductsAsync(productInput);

            // 2. Lấy danh sách danh mục (Để hiển thị các ô icon như Laptop, Điện thoại...)
            var catInput = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 20, // Lấy khoảng 20 danh mục đầu tiên
                SearchValue = ""
            };
            var categories = await CatalogDataService.ListCategoriesAsync(catInput);

            // 3. Truyền danh sách danh mục qua ViewBag để dùng trong vòng lặp icon
            ViewBag.Categories = categories?.DataItems ?? new List<Category>();

            // 4. Trả về View cùng với Model là danh sách sản phẩm
            // Sử dụng đường dẫn cụ thể để đảm bảo ăn đúng file Index trong ShopHome
            return View("~/Views/ShopHome/Index.cshtml", featuredProducts?.DataItems ?? new List<Product>());
        }

        /// <summary>
        /// Hiển thị danh sách danh mục sản phẩm
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var input = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            };
            var categories = await CatalogDataService.ListCategoriesAsync(input);
            return View(categories?.DataItems ?? new List<Category>());
        }

        /// <summary>
        /// Tìm kiếm sản phẩm theo từ khóa
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search(string keyword, int page = 1)
        {
            var input = new ProductSearchInput
            {
                Page = page,
                PageSize = 12,
                SearchValue = keyword ?? "",
                CategoryID = 0,
                SupplierID = 0,
                MinPrice = null,
                MaxPrice = null
            };

            var products = await CatalogDataService.ListProductsAsync(input);
            ViewBag.Keyword = keyword;

            return View(products); // Trả về PagedResult để làm phân trang nếu cần
        }
    }
}