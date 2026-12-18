using Content_Verst_WinUI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Logic
{
    internal class Settings
    {
        public static SettingsItem Current { get; private set; }
        public static async Task LoadAsync(int userId, Database db)
        {
            //Current = await db.GetSettingsByUserIdAsync(userId);
        }
        public static async Task SaveAsync(Database db)
        {
            if (Current != null)
            {
               // await db.UpdateSettingsAsync(Current);
            }
        }
        public static void UpdateFromUI(
            bool visibleData, bool visibleName, bool visibleAbout,
            bool visibleText, bool visibleScences, bool visibleMedia)
        {
            if (Current == null) return;

            Current.Visible_Data = visibleData;
            Current.Visible_Name = visibleName;
            Current.Visible_About = visibleAbout;
            Current.Visible_Text = visibleText;
            Current.Visible_Scences = visibleScences;
            Current.Visible_Media = visibleMedia;
        }
        public static void UpdateFromUI(
            bool visibleData, bool visibleName, bool visibleAbout,
            bool visibleText, bool visibleScences, bool visibleMedia,
            bool hasApproved, string endWord)
        {
            if (Current == null) return;

            Current.Visible_Data = visibleData;
            Current.Visible_Name = visibleName;
            Current.Visible_About = visibleAbout;
            Current.Visible_Text = visibleText;
            Current.Visible_Scences = visibleScences;
            Current.Visible_Media = visibleMedia;
            Current.has_Approved = hasApproved;
            Current.End_Word = endWord;
        }
    }
}
