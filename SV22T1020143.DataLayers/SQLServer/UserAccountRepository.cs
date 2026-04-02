using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020143.DataLayers.Interfaces;
using SV22T1020143.Models.Security;

namespace SV22T1020143.DataLayers.SQLServer
{
    /// <summary>
    /// Cài đặt các phép xử lý dữ liệu liên quan đến tài khoản người dùng
    /// </summary>
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public UserAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Kiểm tra thông tin đăng nhập của người dùng
        /// </summary>
        /// <param name="userName">Tên đăng nhập</param>
        /// <param name="password">Mật khẩu</param>
        /// <returns>
        /// Trả về thông tin tài khoản nếu đăng nhập hợp lệ,
        /// ngược lại trả về null
        /// </returns>
        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            var account = await connection.QueryFirstOrDefaultAsync<UserAccount>(
                @"SELECT 
                        CAST(EmployeeID AS NVARCHAR(50)) AS UserId,
                        Email AS UserName,
                        FullName AS DisplayName,
                        Email,
                        Photo,
                        'Employee' AS RoleNames
                  FROM Employees
                  WHERE Email = @userName
                        AND Password = @password
                        AND IsWorking = 1

                  UNION

                  SELECT 
                        CAST(CustomerID AS NVARCHAR(50)) AS UserId,
                        Email AS UserName,
                        CustomerName AS DisplayName,
                        Email,
                        '' AS Photo,
                        'Customer' AS RoleNames
                  FROM Customers
                  WHERE Email = @userName
                        AND Password = @password
                        AND (IsLocked = 0 OR IsLocked IS NULL)",
                new { userName, password });

            return account;
        }

        /// <summary>
        /// Đổi mật khẩu của tài khoản
        /// </summary>
        /// <param name="userName">Tên đăng nhập</param>
        /// <param name="password">Mật khẩu mới</param>
        /// <returns>true nếu đổi mật khẩu thành công</returns>
        public async Task<bool> ChangePasswordAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            int rows1 = await connection.ExecuteAsync(
                @"UPDATE Employees
                  SET Password = @password
                  WHERE Email = @userName",
                new { userName, password });

            int rows2 = await connection.ExecuteAsync(
                @"UPDATE Customers
                  SET Password = @password
                  WHERE Email = @userName",
                new { userName, password });

            return (rows1 + rows2) > 0;
        }

        /// <summary>
        /// Đăng ký tài khoản mới
        /// </summary>
        /// <param name="userAccount">Thông tin tài khoản</param>
        /// <returns>True nếu đăng ký thành công, ngược lại false</returns>
        public async Task<bool> RegisterAsync(UserAccount userAccount)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"INSERT INTO UserAccounts (UserName, PasswordHash, Email, CreatedDate)
                          VALUES (@UserName, @PasswordHash, @Email, @CreatedDate)";

            var result = await connection.ExecuteAsync(query, new
            {
                userAccount.UserName,
                userAccount.PasswordHash,
                userAccount.Email,
                userAccount.CreatedDate
            });

            return result > 0;
        }

        /// <summary>
        /// Lấy thông tin tài khoản theo tên đăng nhập
        /// </summary>
        /// <param name="userName">Tên đăng nhập</param>
        /// <returns>Thông tin tài khoản hoặc null nếu không tồn tại</returns>
        public async Task<UserAccount?> GetUserByUserNameAsync(string userName)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM UserAccounts WHERE UserName = @UserName";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(query, new { UserName = userName });
        }

        /// <summary>
        /// Lấy thông tin tài khoản theo email
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>Thông tin tài khoản hoặc null nếu không tồn tại</returns>
        public async Task<UserAccount?> GetUserByEmailAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM UserAccounts WHERE Email = @Email";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(query, new { Email = email });
        }

        Task<UserAccount?> IUserAccountRepository.Authorize(string userName, string password)
        {
            throw new NotImplementedException();
        }

        Task<bool> IUserAccountRepository.ChangePasswordAsync(string userName, string password)
        {
            throw new NotImplementedException();
        }
    }
}