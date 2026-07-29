using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Content_Verst_WinUI.Services
{
    internal class Database
    {
        // ⚠️ ИЗМЕНИ ПОД СВОЙ СЕРВЕР!
        private readonly string _connectionString = Config.Instance.GetConnectionString();

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<List<PostItem>> GetPostsByUserIdAsync(int userId)
        {
            var posts = new List<PostItem>();

            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT ID, Users_ID, Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Files, Approved, Published
                FROM TablePost 
                WHERE Users_ID = @Users_ID AND Published = 0
                ORDER BY Date_post ASC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Users_ID", userId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                posts.Add(new PostItem
                {
                    ID = reader.GetInt32(0),
                    UserID = reader.GetInt32(1),
                    Date_post = reader.IsDBNull(2) ? DateTime.MinValue : reader.GetDateTime(2),
                    name_post = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    About_post = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Text_post = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Scenario_post = reader.IsDBNull(6) ? "" : reader.GetString(6),
                    ViewMedia_post = reader.IsDBNull(7) ? "" : reader.GetString(7),
                    Files = reader.IsDBNull(8) ? "" : reader.GetString(8),
                    Approved = reader.IsDBNull(9) ? false : reader.GetBoolean(9),
                    //Published = reader.IsDBNull(9) ? false : reader.GetBoolean(8)
                });
            }

            return posts;
        }

        public async Task<SettingsItem> GetSettingsByUserIdAsync(int userId)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT ID_Users, Visible_Data, Visible_Name, Visible_About, Visible_Text, Visible_Scences, Visible_Media, has_Approved, End_Word
                FROM UserSettings 
                WHERE ID_Users = @ID_Users";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID_Users", userId);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new SettingsItem
                {
                    ID_Users = reader.GetInt32(0),
                    Visible_Data = reader.IsDBNull(1) ? false : reader.GetBoolean(1),
                    Visible_Name = reader.IsDBNull(2) ? false : reader.GetBoolean(2),
                    Visible_About = reader.IsDBNull(3) ? false : reader.GetBoolean(3),
                    Visible_Text = reader.IsDBNull(4) ? false : reader.GetBoolean(4),
                    Visible_Scences = reader.IsDBNull(5) ? false : reader.GetBoolean(5),
                    Visible_Media = reader.IsDBNull(6) ? false : reader.GetBoolean(6),
                    has_Approved = reader.IsDBNull(7) ? false : reader.GetBoolean(7),
                    End_Word = reader.IsDBNull(8) ? "" : reader.GetString(8)
                };
            }

            // Если настроек нет — возвращаем дефолтные
            return new SettingsItem
            {
                ID_Users = userId,
                Visible_Data = true,
                Visible_Name = true,
                Visible_About = true,
                Visible_Text = true,
                Visible_Scences = true,
                Visible_Media = true,
                has_Approved = false,
                End_Word = ""
            };
        }

        public async Task UpdateSettingsAsync(SettingsItem settings)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            // Используем MERGE, чтобы либо обновить существующую запись, либо создать новую
            string query = @"
                MERGE INTO UserSettings AS target
                USING (SELECT @ID_Users AS ID_Users) AS source
                ON target.ID_Users = source.ID_Users
                WHEN MATCHED THEN
                    UPDATE SET 
                        Visible_Data = @Visible_Data,
                        Visible_Name = @Visible_Name,
                        Visible_About = @Visible_About,
                        Visible_Text = @Visible_Text,
                        Visible_Scences = @Visible_Scences,
                        Visible_Media = @Visible_Media,
                        has_Approved = @has_Approved,
                        End_Word = @End_Word
                WHEN NOT MATCHED THEN
                    INSERT (ID_Users, Visible_Data, Visible_Name, Visible_About, Visible_Text, Visible_Scences, Visible_Media, has_Approved, End_Word)
                    VALUES (@ID_Users, @Visible_Data, @Visible_Name, @Visible_About, @Visible_Text, @Visible_Scences, @Visible_Media, @has_Approved, @End_Word);";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID_Users", settings.ID_Users);
            command.Parameters.AddWithValue("@Visible_Data", settings.Visible_Data);
            command.Parameters.AddWithValue("@Visible_Name", settings.Visible_Name);
            command.Parameters.AddWithValue("@Visible_About", settings.Visible_About);
            command.Parameters.AddWithValue("@Visible_Text", settings.Visible_Text);
            command.Parameters.AddWithValue("@Visible_Scences", settings.Visible_Scences);
            command.Parameters.AddWithValue("@Visible_Media", settings.Visible_Media);
            command.Parameters.AddWithValue("@has_Approved", settings.has_Approved);
            command.Parameters.AddWithValue("@End_Word", (object)settings.End_Word ?? DBNull.Value);

            await command.ExecuteNonQueryAsync();
        }

        public async Task AddPostAsync(PostItem post)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO TablePost (Users_ID, Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Files, Approved, Published)
                VALUES (@UserID, @Date_post, @name_post, @About_post, @Text_post, @Scenario_post, @ViewMedia_post, @Files, @Approved, 0)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", post.UserID);
            command.Parameters.AddWithValue("@Date_post", post.Date_post);
            command.Parameters.AddWithValue("@name_post", (object)post.name_post);
            command.Parameters.AddWithValue("@About_post", (object)post.About_post ?? "");
            command.Parameters.AddWithValue("@Text_post", (object)post.Text_post ?? "");
            command.Parameters.AddWithValue("@Scenario_post", (object)post.Scenario_post ?? "");
            command.Parameters.AddWithValue("@ViewMedia_post", (object)post.ViewMedia_post ?? "");
            command.Parameters.AddWithValue("@Files", (object)post.Files ?? DBNull.Value);
            command.Parameters.AddWithValue("@Approved", post.Approved);

            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdatePostAsync(PostItem post)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE TablePost 
                SET Date_post = @Date_post,
                    name_post = @name_post, 
                    About_post = @About_post, 
                    Text_post = @Text_post,
                    Scencens_post = @Scenario_post,
                    ViewMedia_post = @ViewMedia_post,
                    Approved = @Approved,
                    Files=@Files
                WHERE ID = @ID";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", post.ID);
            command.Parameters.AddWithValue("@Date_post", post.Date_post);
            command.Parameters.AddWithValue("@name_post", post.name_post);
            command.Parameters.AddWithValue("@About_post", post.About_post ?? "");
            command.Parameters.AddWithValue("@Text_post", post.Text_post ?? "");
            command.Parameters.AddWithValue("@Scenario_post", post.Scenario_post ?? "");
            command.Parameters.AddWithValue("@ViewMedia_post", post.ViewMedia_post ?? "");
            command.Parameters.AddWithValue("@Files", post.Files ?? "");
            command.Parameters.AddWithValue("@Approved", post.Approved);

            await command.ExecuteNonQueryAsync();
        }

        public async Task DeletePostAsync(int postId)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = "DELETE FROM TablePost WHERE ID = @ID";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", postId);

            await command.ExecuteNonQueryAsync();
        }
    }
}
