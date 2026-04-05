using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LiteCommerceDB;Integrated Security=True;TrustServerCertificate=True";

try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();

    // Check customer 4794 password
    Console.WriteLine("Kiểm tra customer 4794:\n");
    var sql = @"SELECT CustomerID, Email, Password FROM Customers WHERE CustomerID = 4794";
    using (var cmd = new SqlCommand(sql, connection))
    using (var reader = cmd.ExecuteReader())
    {
        if (reader.Read())
        {
            var pw = reader.IsDBNull(2) ? "NULL" : reader.GetString(2);
            Console.WriteLine($"CustomerID: {reader.GetInt32(0)}");
            Console.WriteLine($"Email: {reader.GetString(1)}");
            Console.WriteLine($"Password: {pw}");
            Console.WriteLine($"Password length: {(pw == "NULL" ? 0 : pw.Length)}");

            if (pw != "NULL")
            {
                // Test login
                string testPw = "123456";
                var hash = ComputeMD5(testPw);
                Console.WriteLine($"\nTest login:");
                Console.WriteLine($"  Input password: {testPw}");
                Console.WriteLine($"  Computed hash: {hash}");
                Console.WriteLine($"  Stored hash: {pw}");
                Console.WriteLine($"  Match: {pw == hash}");
            }
        }
    }

    // Also check the newest customer
    Console.WriteLine("\n--- Customer mới nhất ---");
    sql = @"SELECT TOP 1 CustomerID, Email, Password FROM Customers ORDER BY CustomerID DESC";
    using (var cmd = new SqlCommand(sql, connection))
    using (var reader = cmd.ExecuteReader())
    {
        if (reader.Read())
        {
            var pw = reader.IsDBNull(2) ? "NULL" : reader.GetString(2);
            Console.WriteLine($"CustomerID: {reader.GetInt32(0)}");
            Console.WriteLine($"Email: {reader.GetString(1)}");
            Console.WriteLine($"Password: {pw}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Lỗi: {ex.Message}");
}

static string ComputeMD5(string input)
{
    using var md5 = MD5.Create();
    byte[] inputBytes = Encoding.UTF8.GetBytes(input);
    byte[] hashBytes = md5.ComputeHash(inputBytes);
    StringBuilder sb = new StringBuilder();
    foreach (byte b in hashBytes)
        sb.Append(b.ToString("x2"));
    return sb.ToString();
}