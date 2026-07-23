using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Services
{
    internal class SettingsItem
    {
        public int ID_Users { get; set; }
        public bool Visible_Data { get; set; }
        public bool Visible_Name { get; set; }
        public bool Visible_About { get; set; }
        public bool Visible_Text { get; set; }
        public bool Visible_Scences { get; set; }
        public bool Visible_Media { get; set; }
        public bool has_Approved { get; set; }
        public string End_Word { get; set; }
    }
}
