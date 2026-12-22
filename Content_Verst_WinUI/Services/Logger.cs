using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Services
{
    internal class Logger
    {
        private const string LogPath = "Log.txt";

        public Logger()
        {
            if (File.Exists(LogPath))
            {
                File.Delete(LogPath);
            }
        }

        public void Info(string message)
        {
            using var writer = new StreamWriter(LogPath, true, Encoding.UTF8);
            writer.WriteLine($"[{DateTimeOffset.Now}][INFO] {message}");
        }
        public void Warn(string message) {
            using var writer = new StreamWriter(LogPath, true, Encoding.UTF8);
            writer.WriteLine($"[{DateTimeOffset.Now}][WARN] {message}");
        }
        public void Error(string message) {
            using var writer = new StreamWriter(LogPath, true, Encoding.UTF8);
            writer.WriteLine($"[{DateTimeOffset.Now}][ERROR] {message}");
        }
    }
}
