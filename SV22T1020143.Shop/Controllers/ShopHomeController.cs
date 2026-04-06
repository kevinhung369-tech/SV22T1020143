
using Microsoft.AspNetCore.Mvc;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Catalog;
using SV22T1020143.Models.Common;

namespace SV22T1020143.Shop.Controllers
{
    /// <summary>
    /// Controller xử lý trang chủ của Shop
    /// Bao gồm: hiển thị sản phẩm nổi bật, danh mục và tìm kiếm
    /// </summary>
    public class ShopHomeController : Controller
    {
        /// <summary>
        /// Hiển thị trang chủ
        /// Bao gồm danh sách sản phẩm nổi bật và danh mục
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Tạo điều kiện lấy sản phẩm nổi bật
            var input = new ProductSearchInput
            {
                Page = 1,
                PageSize = 8,
                SearchValue = "",
                CategoryID = 0,
                SupplierID = 0,
                MinPrice = null,
                MaxPrice = null
            };

            // Lấy danh sách sản phẩm nổi bật
            var featuredProducts = await CatalogDataService.ListProductsAsync(input);

            // Lấy danh sách danh mục
            var catInput = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            };

            var categories = await CatalogDataService.ListCategoriesAsync(catInput);

            // Truyền dữ liệu sang View bằng ViewBag
            ViewBag.Categories = categories?.DataItems ?? new List<Category>();
            ViewBag.FeaturedProducts = featuredProducts?.DataItems ?? new List<Product>();

            // Trả về View trang chủ
            return View("~/Views/ShopHome/Index.cshtml");
        }

        /// <summary>
        /// Hiển thị danh sách tất cả danh mục sản phẩm
        /// </summary>
        /// <param name="id">Mã danh mục (không bắt buộc)</param>
        [HttpGet]
        public async Task<IActionResult> Categories(int? id)
        {
            // Lấy danh sách danh mục
            var input = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            };

            var categories = await CatalogDataService.ListCategoriesAsync(input);

            // Trả về View danh sách danh mục
            return View(categories?.DataItems ?? new List<Category>());
        }

        /// <summary>
        /// Tìm kiếm sản phẩm theo từ khóa
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <param name="page">Trang hiện tại</param>
        [HttpGet]
        public async Task<IActionResult> Search(string keyword, int page = 1)
        {
            // Tạo điều kiện tìm kiếm sản phẩm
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

            // Lấy danh sách sản phẩm theo từ khóa
            var products = await CatalogDataService.ListProductsAsync(input);

            // Truyền từ khóa sang View
            ViewBag.Keyword = keyword;

            // Trả về kết quả tìm kiếm
            return View(products ?? new PagedResult<Product>());
        }
    }
}
