using Content_Verst_WinUI.Services;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace Content_Verst_WinUI.Logic
{
    internal class PostLogic
    {
        public async void OpenFile(string nameFiles) {
            Config config = new Config();
            var settings = config.readConfig();
            string? path = settings.Path.Path;
            if (!string.IsNullOrEmpty(path))
            {
                string pathFile = path+nameFiles;
                var file = await StorageFile.GetFileFromPathAsync(pathFile);
                if (File.Exists(pathFile)) {
                    await Windows.System.Launcher.LaunchFileAsync(file);
                }
            }
        }
        public async void OpenFile(string nameFiles, DateTime date)
        {
            Config config = new Config();
            var settings = config.readConfig();
            string? path = settings.Path.Path;
            if (!string.IsNullOrEmpty(path))
            {
                nameFiles = date.ToString("yyyyddMM") + "_" +nameFiles;
                string pathFile = path + nameFiles;
                var file = await StorageFile.GetFileFromPathAsync(pathFile);
                if (File.Exists(pathFile))
                {
                    await Windows.System.Launcher.LaunchFileAsync(file);
                }
            }
        }
    }
}
