namespace SV22T1020143.Shop.Models
{
    /// <summary>
    /// Model ??i di?n cho m?t m?t hàng trong gi? hàng
    /// </summary>
    public class CartItem
    {
        /// <summary>
        /// Mã m?t hàng
        /// </summary>
        public int ProductID { get; set; }

        /// <summary>
        /// Tên m?t hàng
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Giá bán
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// S? l??ng
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// ??n v? tính
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// ?nh s?n ph?m
        /// </summary>
        public string? Photo { get; set; }

        /// <summary>
        /// Tính t?ng giá tr? c?a m?t hàng (Giá × S? l??ng)
        /// </summary>
        public decimal TotalPrice => SalePrice * Quantity;
    }
}
