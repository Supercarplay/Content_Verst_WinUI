using Content_Verst_WinUI.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Windows.System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Content_Verst_WinUI.Services
{
    internal class AuthServices
    {
        private readonly string connectionString = Config.Instance.GetConnectionString();
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public async Task<int> GetIDUser(string login, string password)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT ID, Name_Users, Password_Users
                FROM Login
                WHERE Name_Users=@login";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@login", login);

            using var reader = await command.ExecuteReaderAsync();
            if (reader.Read()) {
                string dbPassword=reader["Password_Users"].ToString();
                if (dbPassword == password)
                {
                    int ID = Convert.ToInt32(reader["ID"]);
                    return ID;
                }
            }
            return -1;
        }

        public string HashPassword(string password)
        {
            string salt = "Content_Verst_Salt";
            string saltedPassword = password + salt;
            byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword);
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToHexString(hash).ToLower();
            }
        }
    }
}