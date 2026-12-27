using Content_Verst_WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.Windows.Storage.Pickers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.UI.WindowManagement;

namespace Content_Verst_WinUI.Logic
{
    internal class FileSystem
    {
        private string? path;
        public string? OldNameFile { get; set; }
        public string? NewPathFile { get; set; }

        public FileSystem() {
            Config config = new Config();
            var settings = config.readConfig();
            path = settings.Path.Path;
        }

        /// <summary>
        /// Открытие файла из таблицы или без дополнений
        /// </summary>
        /// <param name="nameFiles">Название файла в система</param>
        public async void OpenFile(string nameFiles)
        {
            if (!string.IsNullOrEmpty(path))
            {
                string pathFile = path + nameFiles;
                
                if (File.Exists(pathFile))
                {
                    var file = await StorageFile.GetFileFromPathAsync(pathFile);
                    await Windows.System.Launcher.LaunchFileAsync(file);
                }
            }
        }
        /// <summary>
        /// Открытыие файла с дополнением
        /// </summary>
        /// <param name="nameFiles">Название файла в система</param>
        /// <param name="date">Дополнение в виде даты. Дополняется как "yyyyddMM_"</param>
        public async void OpenFile(string nameFiles, DateTime date)
        {
            if (!string.IsNullOrEmpty(path))
            {
                nameFiles = date.ToString("yyyyddMM") + "_" + nameFiles;
                string pathFile = path + nameFiles;
                
                if (File.Exists(pathFile))
                {
                    var file = await StorageFile.GetFileFromPathAsync(pathFile);
                    await Windows.System.Launcher.LaunchFileAsync(file);
                }
            }
        }

        public async Task OverwriteFile(string NewNameFile)
        {
            if(NewNameFile!=null && NewPathFile!=null){ 
            string OldFilePath = path + OldNameFile;
            if (File.Exists(OldFilePath))
            {
                File.Delete(OldFilePath);
            }
            string ServerPath = path + NewNameFile;
            File.Copy(NewPathFile, ServerPath);
            }
            OldNameFile = null;
            NewPathFile=null;
        }
        public async Task SaveFile(string NewNameFile)
        {
            if (NewPathFile != null)
            {
                string ServerPath = path + NewNameFile;
                File.Copy(NewPathFile, ServerPath);
            }
            OldNameFile = null;
            NewPathFile = null;
        }

        public async Task DeleteFile()
        {
            string FilePath = path + OldNameFile;
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
            OldNameFile = null;
            NewPathFile = null;
        }
    }
}