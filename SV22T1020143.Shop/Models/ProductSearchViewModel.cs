using SV22T1020143.Models.Common;
using SV22T1020143.Models.Catalog;

namespace SV22T1020143.Shop.Models
{
    /// <summary>
    /// ViewModel dùng ?? tìm ki?m và hi?n th? danh sách s?n ph?m v?i phân trang
    /// </summary>
    public class ProductSearchViewModel
    {
        /// <summary>
        /// ??u vào tìm ki?m
        /// </summary>
        public ProductSearchInput SearchInput { get; set; } = new();

        /// <summary>
        /// K?t qu? tìm ki?m
        /// </summary>
        public PagedResult<Product> SearchResult { get; set; } = new();

        /// <summary>
        /// Danh sách các danh m?c
        /// </summary>
        public List<Category> Categories { get; set; } = new();
    }
}
