namespace SV22T1020143.Shop.Models
{
    /// <summary>
    /// ViewModel dùng ?? ??i m?t kh?u
    /// </summary>
    public class ChangePasswordViewModel
    {
        /// <summary>
        /// M?t kh?u c?
        /// </summary>
        public string OldPassword { get; set; } = string.Empty;

        /// <summary>
        /// M?t kh?u m?i
        /// </summary>
        public string NewPassword { get; set; } = string.Empty;

        /// <summary>
        /// Xác nh?n m?t kh?u m?i
        /// </summary>
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
