using Dapper;
using SV22T1020143.DataLayers.Interfaces;
using SV22T1020143.Models.Security;

namespace SV22T1020143.DataLayers.SQLServer
{
    public class CustomerAccountRepository : BaseRepository, IUserAccountRepository
    {
        public CustomerAccountRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<UserAccount?> Authorize(string userName, string password)
        {
            using var connection = GetConnection();

            string sql = @"SELECT 
                               CustomerID AS UserId,
                               Email AS UserName,
                               CustomerName AS DisplayName,
                               Email,
                               '' AS Photo,
                               'customer' AS RoleNames
                           FROM Customers
                           WHERE Email=@userName 
                                 AND Password=@password 
                                 AND IsLocked=0";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(
                sql,
                new { userName, password }
            );
        }

        public async Task<bool> ChangePasswordAsync(string userName, string password)
        {
            using var connection = GetConnection();

            string sql = @"UPDATE Customers
                           SET Password=@password
                           WHERE Email=@userName";

            return await connection.ExecuteAsync(sql,
                new { userName, password }) > 0;
        }

        public async Task<bool> RegisterAsync(UserAccount userAccount)
        {
            using var connection = GetConnection();

            string sql = @"INSERT INTO Customers (CustomerName, Email, Password, CreatedDate)
                           VALUES (@DisplayName, @Email, @PasswordHash, @CreatedDate)";

            return await connection.ExecuteAsync(sql, new
            {
                userAccount.DisplayName,
                userAccount.Email,
                userAccount.PasswordHash,
                userAccount.CreatedDate
            }) > 0;
        }

        public async Task<UserAccount?> GetUserByUserNameAsync(string userName)
        {
            using var connection = GetConnection();

            string sql = @"SELECT 
                               CustomerID AS UserId,
                               Email AS UserName,
                               CustomerName AS DisplayName,
                               Email,
                               '' AS Photo,
                               'customer' AS RoleNames
                           FROM Customers
                           WHERE Email = @UserName";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { UserName = userName });
        }

        public async Task<UserAccount?> GetUserByEmailAsync(string email)
        {
            using var connection = GetConnection();

            string sql = @"SELECT 
                               CustomerID AS UserId,
                               Email AS UserName,
                               CustomerName AS DisplayName,
                               Email,
                               '' AS Photo,
                               'customer' AS RoleNames
                           FROM Customers
                           WHERE Email = @Email";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { Email = email });
        }
    }
}