using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Content_Verst_WinUI.Services
{
    internal class Database
    {
        private readonly string connectionString;
        public Database() {
            Config config = new Config();
            var settings = config.readConfig();
            connectionString =
                       $"Server={settings.Database.Server};" +
                       $"Database={settings.Database.DatabaseName};" +
                       $"User Id={settings.Database.User};" +
                       $"Password={settings.Database.Password};" +
                       $"TrustServerCertificate={settings.Database.TrustServerCertificate};" +
                       $"Connection Timeout=5;";
        }
        
        public async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = new SqlConnection(connectionString);
            try
            {
                await connection.OpenAsync();
                return connection;
            }
            catch{
                Console.Write("Подключение не произошло");
                await connection.DisposeAsync();
                throw;
            }
        }
    }
}
