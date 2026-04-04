namespace SV22T1020143.Shop.Models
{
    /// <summary>
    /// ViewModel dùng ?? c?p nh?t thông tin cá nhân c?a khách hàng
    /// </summary>
    public class UpdateProfileViewModel
    {
        /// <summary>
        /// Mã khách hàng
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Tên liên h?
        /// </summary>
        public string? ContactName { get; set; }

        /// <summary>
        /// S? ?i?n tho?i
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// ??a ch?
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// T?nh/thành ph?
        /// </summary>
        public string? Province { get; set; }
    }
}
