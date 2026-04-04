namespace SV22T1020143.Shop.Models
{
    /// <summary>
    /// ViewModel dùng ?? ??ng ký tài kho?n
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// M?t kh?u
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Xác nh?n m?t kh?u
        /// </summary>
        public string ConfirmPassword { get; set; } = string.Empty;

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
