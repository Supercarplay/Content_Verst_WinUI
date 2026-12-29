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
        private App app = ((App)Application.Current);
        private int UserID = ((App)Application.Current).userSession.Id;
        public SettingsService(Database dbApp) {
            db = dbApp;
        }
        public async Task<SettingsInfo> GetSettingsAsync() 
        {
            SettingsInfo settings = new SettingsInfo();
            try
            {
                await using var connection = await db.GetConnectionAsync();
                string query = @"SELECT Visible_Data, Visible_Name, Visible_About, Visible_Text, Visible_Scences, Visible_Media, has_Approved, End_Word
                        FROM UserSettings 
                        WHERE ID_Users=@ID";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ID", UserID);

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
                app.log.Error(ex.Message);
                throw new ServerException("Получить настройки пользователя не получилось. Восстановите соединение с сервером.");
            }
        }

        public async Task UpdateSettingsAsync(SettingsInfo settings)
        {
            
            try
            {
                await using var connection = await db.GetConnectionAsync();
                string query = @"UPDATE UserSettings
                                SET Visible_Data = @Visible_Data,
                                    Visible_Name = @Visible_Name,
                                    Visible_About = @Visible_About,
                                    Visible_Text = @Visible_Text,
                                    Visible_Scences = @Visible_Scences,
                                    Visible_Media = @Visible_Media,
                                    has_Approved = @has_Approved,
                                    End_Word = @End_Word 
                                WHERE ID_Users=@ID";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Visible_Data", settings.Visible_Data);
                command.Parameters.AddWithValue("@Visible_Name", settings.Visible_Name);
                command.Parameters.AddWithValue("@Visible_About", settings.Visible_About);
                command.Parameters.AddWithValue("@Visible_Text", settings.Visible_Text);
                command.Parameters.AddWithValue("@Visible_Scences", settings.Visible_Scences);
                command.Parameters.AddWithValue("@Visible_Media", settings.Visible_Media);
                command.Parameters.AddWithValue("@has_Approved", settings.has_Approved);
                command.Parameters.AddWithValue("@End_Word", (object?)settings.End_Word ?? DBNull.Value);
                command.Parameters.AddWithValue("@ID", UserID);

                var result = await command.ExecuteNonQueryAsync();

                if (result == 0) {
                    throw new ServerException("Настройки пользователя не найдены в базе данных!");
                }
            }
            catch (SqlException ex)
            {
                app.log.Error(ex.Message);
                throw new ServerException("Обновить список постов не получилось. Восстановите соединение с сервером.");
            }
        }
    }
}
