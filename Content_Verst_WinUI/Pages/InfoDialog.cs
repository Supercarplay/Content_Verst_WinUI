using Content_Verst_WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Pages
{
    internal class InfoDialog
    {
        private readonly Logger log;
        public InfoDialog(Logger logger) { log = logger; }
        public async Task ShowErrorDialog(string message, Microsoft.UI.Xaml.XamlRoot xamlRoot)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = xamlRoot,
                Title = "Ошибка",
                Content = message,
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }
        public async Task ShowInfoDialog(string message, Microsoft.UI.Xaml.XamlRoot xamlRoot)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = xamlRoot,
                Title = "Информация",
                Content = message,
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }
    }
}
