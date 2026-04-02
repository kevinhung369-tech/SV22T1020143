using SV22T1020143.Models.Security;

namespace SV22T1020143.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu liên quan đến tài khoản
    /// </summary>
    public interface IUserAccountRepository
    {
        /// <summary>
        /// Kiểm tra xem tên đăng nhập và mật khẩu có hợp lệ không
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>
        /// Trả về thông tin của tài khoản nếu thông tin đăng nhập hợp lệ,
        /// ngược lại trả về null
        /// </returns>
        Task<UserAccount?> Authorize(string userName, string password);
        /// <summary>
        /// Đổi mật khẩu của tài khoản
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<bool> ChangePasswordAsync(string userName, string password);
        /// <summary>
        /// Đăng ký tài khoản mới
        /// </summary>
        /// <param name="userAccount"></param>
        /// <returns>Trả về true nếu đăng ký thành công, ngược lại false</returns>
        Task<bool> RegisterAsync(UserAccount userAccount);
        /// <summary>
        /// Lấy thông tin tài khoản theo tên đăng nhập
        /// </summary>
        /// <param name="userName"></param>
        /// <returns>Thông tin tài khoản hoặc null nếu không tồn tại</returns>
        Task<UserAccount?> GetUserByUserNameAsync(string userName);
        /// <summary>
        /// Lấy thông tin tài khoản theo email
        /// </summary>
        /// <param name="email"></param>
        /// <returns>Thông tin tài khoản hoặc null nếu không tồn tại</returns>
        Task<UserAccount?> GetUserByEmailAsync(string email);
    }
}
