using Content_Verst_WinUI.Logic;
using Microsoft.Data.SqlClient;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.System;

namespace Content_Verst_WinUI.Services
{
    internal class SettingsService
    {
        private readonly Database db;
        private App Main = ((App)Application.Current);
        public SettingsService(Database dbApp) {
            db = dbApp;
        }
        public async Task<SettingsInfo> GetSettingsAsync(int Userid) 
        {
            SettingsInfo settings = new SettingsInfo();
            try
            {
                await using var connection = await db.GetConnectionAsync();
                string query = @"SELECT Visible_Data, Visible_Name, Visible_About, Visible_Text, Visible_Scences, Visible_Media, has_Approved, End_Word
                        FROM UserSettings 
                        WHERE Users_ID=@ID";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ID", Userid);

                using var reader = await command.ExecuteReaderAsync();

                while (reader.Read())
                {
                    settings.Visible_Data = Convert.ToBoolean(reader["Visible_Data"]);
                    settings.Visible_Name = Convert.ToBoolean(reader["Visible_Name"]);
                    settings.Visible_About = Convert.ToBoolean(reader["Visible_About"]);
                    settings.Visible_Text = Convert.ToBoolean(reader["Visible_Text"]);
                    settings.Visible_Scences = Convert.ToBoolean(reader["Visible_Scences"]);
                    settings.Visible_Media = Convert.ToBoolean(reader["Visible_Media"]);
                    settings.has_Approved = Convert.ToBoolean(reader["has_Approved"]);
                    settings.End_Word = reader["End_Word"].ToString();
                }
                return settings;
            }
            catch (SqlException ex)
            {
                Main.log.Error(ex.Message);
                throw new ServerException("Обновить список постов не получилось. Восстановите соединение с сервером.");
            }
        }
    }
}
