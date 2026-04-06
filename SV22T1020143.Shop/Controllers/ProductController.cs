
using Microsoft.AspNetCore.Mvc;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Catalog;
using SV22T1020143.Models.Common;
using SV22T1020143.Shop.Models;

namespace SV22T1020143.Shop.Controllers
{
    /// <summary>
    /// Controller xử lý các chức năng liên quan đến sản phẩm
    /// Bao gồm: xem danh sách, tìm kiếm, xem chi tiết sản phẩm
    /// </summary>
    public class ProductController : Controller
    {
        /// <summary>
        /// Số lượng sản phẩm hiển thị trên mỗi trang
        /// </summary>
        private const int PAGE_SIZE = 12;

        /// <summary>
        /// Hiển thị danh sách sản phẩm
        /// Có hỗ trợ phân trang, lọc theo danh mục và giá, tìm kiếm
        /// </summary>
        /// <param name="page">Trang hiện tại</param>
        /// <param name="categoryId">Mã danh mục</param>
        /// <param name="minPrice">Giá thấp nhất</param>
        /// <param name="maxPrice">Giá cao nhất</param>
        /// <param name="searchValue">Từ khóa tìm kiếm</param>
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int categoryId = 0,
            decimal? minPrice = null, decimal? maxPrice = null, string searchValue = "")
        {
            // Tạo điều kiện tìm kiếm sản phẩm
            var input = new ProductSearchInput
            {
                Page = page,
                PageSize = PAGE_SIZE,
                CategoryID = categoryId,
                SupplierID = 0,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SearchValue = searchValue
            };

            // Lấy danh sách sản phẩm từ database
            var products = await CatalogDataService.ListProductsAsync(input);

            // Lấy danh sách danh mục để hiển thị bộ lọc
            var categoriesInput = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            };

            var categories = await CatalogDataService.ListCategoriesAsync(categoriesInput);

            // Gộp dữ liệu vào ViewModel
            var model = new ProductSearchViewModel
            {
                SearchInput = input,
                SearchResult = products,
                Categories = categories.DataItems
            };

            // Trả về View hiển thị danh sách sản phẩm
            return View("~/Views/Product/Index.cshtml", model);
        }

        /// <summary>
        /// Hiển thị chi tiết sản phẩm
        /// Bao gồm thông tin, thuộc tính và hình ảnh
        /// </summary>
        /// <param name="id">Mã sản phẩm</param>
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            // Lấy thông tin sản phẩm
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }

            // Lấy danh sách thuộc tính của sản phẩm
            var attributes = await CatalogDataService.ListAttributesAsync(id);

            // Lấy danh sách hình ảnh của sản phẩm
            var photos = await CatalogDataService.ListPhotosAsync(id);

            // Truyền dữ liệu sang View
            ViewBag.Attributes = attributes;
            ViewBag.Photos = photos;

            return View("~/Views/Product/Detail.cshtml", product);
        }

        /// <summary>
        /// Tìm kiếm sản phẩm theo từ khóa
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <param name="page">Trang hiện tại</param>
        [HttpGet]
        public async Task<IActionResult> Search(string keyword, int page = 1)
        {
            // Tạo điều kiện tìm kiếm
            var input = new ProductSearchInput
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = keyword ?? "",
                CategoryID = 0,
                SupplierID = 0
            };

            // Lấy danh sách sản phẩm phù hợp
            var products = await CatalogDataService.ListProductsAsync(input);

            // Hiển thị kết quả bằng View danh sách sản phẩm
            return View("~/Views/Product/Index.cshtml", products);
        }

        /// <summary>
        /// Lọc sản phẩm theo danh mục
        /// </summary>
        /// <param name="categoryId">Mã danh mục</param>
        /// <param name="page">Trang hiện tại</param>
        [HttpGet]
        public async Task<IActionResult> GetProductsByCategory(int categoryId, int page = 1)
        {
            // Chuyển hướng về trang Index với tham số category
            return RedirectToAction("Index", new { categoryId, page });
        }
    }
}

