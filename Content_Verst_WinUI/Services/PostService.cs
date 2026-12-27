using Content_Verst_WinUI.Logic;
using Microsoft.Data.SqlClient;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Services
{
    internal class PostService
    {
        private readonly Database db;
        private App Main = ((App)Application.Current);
        public PostService(Database database)
        {
            db = database;
        }

        public async Task<List<ContentElement>> GetAllPosts(int Userid) {
            List<ContentElement> postList = new List<ContentElement>();
            try
            {
                await using var connection = await db.GetConnectionAsync();
                string query = @"SELECT ID, Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Files, Published, Approved
                        FROM TablePost 
                        WHERE Users_ID=@ID
                        ORDER BY Date_post ASC";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ID", Userid);

                using var reader = await command.ExecuteReaderAsync();

                while (reader.Read())
                {
                    ContentElement post = new ContentElement();
                    post.ID = Convert.ToInt32(reader["ID"]);
                    post.dateTime = Convert.ToDateTime(reader["Date_post"]);
                    post.NamePost = reader["name_post"].ToString();
                    post.AboutPost = reader["About_post"].ToString();
                    post.TextPost = reader["Text_post"].ToString();
                    post.ScriptPost = reader["Scencens_post"].ToString();
                    post.ViewMediaPost = reader["ViewMedia_post"].ToString();
                    post.FileURL = reader["Files"].ToString();
                    post.IsPublished = Convert.ToBoolean(reader["Published"]);
                    post.IsApproved = Convert.ToBoolean(reader["Approved"]);
                    postList.Add(post);
                }
                return postList;
            }
            catch (SqlException ex) {
                Main.log.Error(ex.Message);
                throw new ServerException("Обновить список постов не получилось. Восстановите соединение с сервером.");
            }
        }
        /// <summary>
        /// Ассинхроное добавление в базу данных поста
        /// </summary>
        /// <param name="NewPost">Пост который должен будет добавлен в Базу данных</param>
        public async Task AddAsyncPost(ContentElement NewPost)
        {
            try
            {
                int UserID = ((App)Application.Current).userSession.Id;
                await using var connection = await db.GetConnectionAsync();
                string query = @"INSERT INTO TablePost (Users_ID, Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Files, Published, Approved)
                            VALUES (@ID, @Date_post, @name_post, @About_post, @Text_post, @Scencens_post, @ViewMedia_post, @Files, @Published, @Approved)";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ID", UserID);
                command.Parameters.AddWithValue("@Date_post", NewPost.dateTime);
                command.Parameters.AddWithValue("@name_post", (object?)NewPost.NamePost ?? DBNull.Value);
                command.Parameters.AddWithValue("@About_post", (object?)NewPost.AboutPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@Text_post", (object?)NewPost.TextPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@Scencens_post", (object?)NewPost.ScriptPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@ViewMedia_post", (object?)NewPost.ViewMediaPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@Files", (object?)NewPost.FileURL ?? DBNull.Value);
                command.Parameters.AddWithValue("@Published", NewPost.IsPublished);
                command.Parameters.AddWithValue("@Approved", NewPost.IsApproved);

                var count = await command.ExecuteNonQueryAsync();
                if (count == 0)
                {
                    Main.log.Warn($"Не удалось найти пост {NewPost.ID} от пользователя {UserID}");
                    throw new ServerException("Добавить пост не удалось!");
                }
            }catch (SqlException ex) {
                Main.log.Error(ex.Message);
                throw new ServerException("Добавить пост не получилось. Восстановите соединение с сервером.");
            }
        }
        /// <summary>
        /// Ассинхронное удаление выбранного поста из базы данных
        /// </summary>
        /// <param name="postId">ID поста, который подлежит удалению</param>
        public async Task DeleteAsyncPost(int postId)
        {
            try
            {
                int UserID = ((App)Application.Current).userSession.Id;
                await using var connection = await db.GetConnectionAsync();
                string query = @"DELETE FROM TablePost
                            WHERE ID=@postID AND Users_ID=@ID";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@postID", postId);
                command.Parameters.AddWithValue("@ID", UserID);

                var count = await command.ExecuteNonQueryAsync();
                if (count == 0)
                {
                    Main.log.Warn($"Не удалось найти пост {postId} от пользователя {UserID}");
                    throw new ServerException("Пост не найден в базе данных. Удалить не удалось!");
                }
            }
            catch (SqlException ex)
            {
                Main.log.Error("Потеряно соеднинение с сервером при удаление поста. "+ex.Message);
                throw new ServerException("Удалить пост не получилось. Восстановите соединение с сервером.");
            }
        }
        /// <summary>
        /// Обновление существеющих постов в базе данных
        /// </summary>
        /// <param name="UpdatePost">Пост подлежащий обновлению</param>
        public async Task UpdateAsyncPost(ContentElement UpdatePost)
        {
            try
            {
                int UserID = ((App)Application.Current).userSession.Id;
                await using var connection = await db.GetConnectionAsync();
                string query = @"UPDATE TablePost 
                                SET Date_post=@Date_post, 
                                    name_post=@name_post, 
                                    About_post=@About_post, 
                                    Text_post=@Text_post, 
                                    Scencens_post=@Scencens_post, 
                                    ViewMedia_post=@ViewMedia_post, 
                                    Files=@Files, 
                                    Published=@Published, 
                                    Approved=@Approved
                                WHERE ID=@postID AND Users_ID=@UsersID";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@postID", UpdatePost.ID);
                command.Parameters.AddWithValue("@UsersID", UserID);
                command.Parameters.AddWithValue("@Date_post", UpdatePost.dateTime);
                command.Parameters.AddWithValue("@name_post", (object?)UpdatePost.NamePost??DBNull.Value);
                command.Parameters.AddWithValue("@About_post", (object?)UpdatePost.AboutPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@Text_post", (object?)UpdatePost.TextPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@Scencens_post", (object?)UpdatePost.ScriptPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@ViewMedia_post", (object?)UpdatePost.ViewMediaPost ?? DBNull.Value);
                command.Parameters.AddWithValue("@Files", (object?)UpdatePost.FileURL ?? DBNull.Value);
                command.Parameters.AddWithValue("@Published", UpdatePost.IsPublished);
                command.Parameters.AddWithValue("@Approved", UpdatePost.IsApproved);

                var count = await command.ExecuteNonQueryAsync();
                if (count == 0)
                {
                    Main.log.Warn($"Не удалось найти пост {UpdatePost.ID} от пользователя {UserID}");
                    throw new ServerException("Пост не найден в базе данных. Обновить не удалось!");
                }
            }
            catch (SqlException ex)
            {
                Main.log.Error(ex.Message);
                throw new ServerException("Обновить пост в базе данных не удалось. Восстановите соединение с сервером.");
            }
        }
    }
}
