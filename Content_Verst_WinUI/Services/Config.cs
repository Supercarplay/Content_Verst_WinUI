using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Services
{
    internal class Config
    {
        private static Config _instance;
        private static readonly object _lock = new object();

        private readonly AppConfig _config;

        private Config()
        {
            _config = LoadConfig();
        }

        public static Config Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new Config();
                        }
                    }
                }
                return _instance;
            }
        }

        private AppConfig LoadConfig()
        {
            try
            {
                // Путь к config.json в папке приложения
                string configPath = System.IO.Path.Combine(AppContext.BaseDirectory, "config.json");

                if (!File.Exists(configPath))
                {
                    throw new FileNotFoundException($"Файл конфигурации не найден: {configPath}\n\nСкопируйте config.example.json в config.json и настройте его.");
                }

                string json = File.ReadAllText(configPath);
                return JsonSerializer.Deserialize<AppConfig>(json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки конфигурации: {ex.Message}", ex);
            }
        }

        public string GetConnectionString()
        {
            var db = _config.Database;
            return $"Server={db.Server};" +
                   $"Database={db.DatabaseName};" +
                   $"User Id={db.UserId};" +
                   $"Password={db.Password};" +
                   $"TrustServerCertificate={db.TrustServerCertificate};" +
                   $"Connection Timeout=5;";
        }

        public int GetCurrentUserId()
        {
            return _config.App.CurrentUserId;
        }
    }

    // Модели конфигурации
    public class AppConfig
    {
        public DatabaseConfig Database { get; set; }
        public AppSettings App { get; set; }
    }

    public class DatabaseConfig
    {
        public string Server { get; set; }
        public string DatabaseName { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public bool TrustServerCertificate { get; set; }
    }

    public class AppSettings
    {
        public int CurrentUserId { get; set; }
    }
}