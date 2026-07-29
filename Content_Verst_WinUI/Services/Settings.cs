using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Services
{
    internal class Settings
    {
        public static SettingsItem Current { get; private set; }

        /// <summary>
        /// Загружает настройки пользователя из БД при запуске
        /// </summary>
        public static async Task LoadAsync(int userId, Database db)
        {
            Current = await db.GetSettingsByUserIdAsync(userId);
        }

        /// <summary>
        /// Сохраняет текущие настройки из памяти обратно в БД
        /// </summary>
        public static async Task SaveAsync(Database db)
        {
            if (Current != null)
            {
                await db.UpdateSettingsAsync(Current);
            }
        }

        /// <summary>
        /// Применяет настройки из памяти к объекту SettingsItem (для обновления перед сохранением)
        /// </summary>
        // Версия с 6 параметрами (для текущего UI)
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
            // has_Approved и End_Word не меняем
        }

        // Версия с 8 параметрами (полная, для будущего UI)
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
