using Microsoft.AspNetCore.Mvc;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Catalog;
using SV22T1020143.Models.Common;
using SV22T1020143.Shop.Models;

namespace SV22T1020143.Shop.Controllers
{
    public class ProductController : Controller
    {
        private const int PAGE_SIZE = 12;

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int categoryId = 0,
            decimal? minPrice = null, decimal? maxPrice = null, string searchValue = "")
        {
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

            var products = await CatalogDataService.ListProductsAsync(input);

            // Lấy danh sách categories cho filter
            var categoriesInput = new PaginationSearchInput { Page = 1, PageSize = 100, SearchValue = "" };
            var categories = await CatalogDataService.ListCategoriesAsync(categoriesInput);

            var model = new ProductSearchViewModel
            {
                SearchInput = input,
                SearchResult = products,
                Categories = categories.DataItems
            };

            // Ép hệ thống đọc file Index.cshtml ở ngoài cùng
            return View("~/Views/Product/Index.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }

            // Lấy thêm thuộc tính và ảnh của sản phẩm
            var attributes = await CatalogDataService.ListAttributesAsync(id);
            var photos = await CatalogDataService.ListPhotosAsync(id);

            ViewBag.Attributes = attributes;
            ViewBag.Photos = photos;

            // Ép hệ thống đọc file Detail.cshtml ở ngoài cùng
            return View("~/Views/Product/Detail.cshtml", product);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string keyword, int page = 1)
        {
            var input = new ProductSearchInput
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = keyword ?? "",
                CategoryID = 0,
                SupplierID = 0
            };

            var products = await CatalogDataService.ListProductsAsync(input);

            // Ép hệ thống đọc file Index.cshtml cho kết quả tìm kiếm
            return View("~/Views/Product/Index.cshtml", products);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductsByCategory(int categoryId, int page = 1)
        {
            return RedirectToAction("Index", new { categoryId, page });
        }
    }
}