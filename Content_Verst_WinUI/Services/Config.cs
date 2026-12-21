using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Storage.Streams;

namespace Content_Verst_WinUI.Services
{
    internal class Config
    {
        string configPath = System.IO.Path.Combine(AppContext.BaseDirectory, "config.json");

        public AppConfig readConfig(){
            try
            {
                if (!File.Exists(configPath))
                {
                    throw new FileNotFoundException("Файла нету");
                }

                string json = File.ReadAllText(configPath);
                return JsonSerializer.Deserialize<AppConfig>(json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки конфигурации: {ex.Message}", ex);
            }
        }
    }

    public class AppConfig { 
        public DatabaseConfig Database {  get; set; }
        public PathConfig Path { get; set; }
        
    }

    public class DatabaseConfig{
        public string? Server { get; set; }
        public string? DatabaseName { get; set; }
        public string? User { get; set; }
        public string? Password { get; set; }
        public bool? TrustServerCertificate { get; set; }
    }

    public class PathConfig {
        public string? Path { get; set; }
    }
}
