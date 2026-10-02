using Content_Verst_WinUI.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.System;

namespace Content_Verst_WinUI.AuthServices
{
    internal class DBAuth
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
    }
}