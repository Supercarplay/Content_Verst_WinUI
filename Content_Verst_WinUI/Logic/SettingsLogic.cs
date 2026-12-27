using Content_Verst_WinUI.Services;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Logic
{
    internal class SettingsLogic
    {
        private App app = (App)Application.Current;
        private SettingsService service = new(((App)Application.Current).db);
        public async Task<SettingsInfo> GetSettingsAsync() 
        {
            var settings = await service.GetSettingsAsync();
            return settings;
        }
    }
}
