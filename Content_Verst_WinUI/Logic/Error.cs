using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Logic
{
    internal class Error
    {
        public async Task ShowErrorDialog(string message)
        {
            var dialog = new ContentDialog
            {
                //XamlRoot = (App)Application.XamlRoot,
                Title = "Ошибка",
                Content = message,
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }
    }
}
