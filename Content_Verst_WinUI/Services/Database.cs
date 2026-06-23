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
                SELECT ID, Users_ID, Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Approved, Published
                FROM TablePost 
                WHERE Users_ID = @Users_ID AND Published = 0
                ORDER BY Date_post DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Users_ID", userId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                posts.Add(new PostItem
                {
                    ID = reader.GetInt32(0),
                    UserID = reader.GetInt32(1),
                    Date_post = reader.GetValue(2).ToString(),
                    name_post = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    About_post = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Text_post = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Scenario_post = reader.IsDBNull(6) ? "" : reader.GetString(6),
                    ViewMedia_post = reader.IsDBNull(7) ? "" : reader.GetString(7),
                    //Approved = reader.IsDBNull(8) ? false : reader.GetBoolean(10),
                    //Published = reader.IsDBNull(9) ? false : reader.GetBoolean(8)
                });
            }

            return posts;
        }

        public async Task AddPostAsync(PostItem post)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO TablePost (UserID, Date_post, name_post, About_post, Text_post, Scenario_post, ViewMedia_post, Approved, Published)
                VALUES (@UserID, @Date_post, @name_post, @About_post, @Text_post, @Scenario_post, @ViewMedia_post, @Approved, 0)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", post.UserID);
            command.Parameters.AddWithValue("@Date_post", post.Date_post);
            command.Parameters.AddWithValue("@name_post", post.name_post);
            command.Parameters.AddWithValue("@About_post", post.About_post ?? "");
            command.Parameters.AddWithValue("@Text_post", post.Text_post ?? "");
            command.Parameters.AddWithValue("@Scenario_post", post.Scenario_post ?? "");
            command.Parameters.AddWithValue("@ViewMedia_post", post.ViewMedia_post ?? "");
            command.Parameters.AddWithValue("@Approved", post.Approved);

            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdatePostAsync(PostItem post)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE TablePost 
                SET name_post = @name_post, 
                    About_post = @About_post, 
                    Text_post = @Text_post,
                    Scenario_post = @Scenario_post,
                    ViewMedia_post = @ViewMedia_post,
                    Approved = @Approved
                WHERE ID = @ID";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", post.ID);
            command.Parameters.AddWithValue("@name_post", post.name_post);
            command.Parameters.AddWithValue("@About_post", post.About_post ?? "");
            command.Parameters.AddWithValue("@Text_post", post.Text_post ?? "");
            command.Parameters.AddWithValue("@Scenario_post", post.Scenario_post ?? "");
            command.Parameters.AddWithValue("@ViewMedia_post", post.ViewMedia_post ?? "");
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
