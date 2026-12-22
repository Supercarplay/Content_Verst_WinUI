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
        public PostService(Database database)
        {
            db = database;
        }

        public async Task<List<ContentElement>> GetAllPosts(int Userid) {
            List<ContentElement> postList = new List<ContentElement>();
            
            await using var connection = await db.GetConnectionAsync();
            string query = @"SELECT ID, Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Files, Published, Approved
                        FROM TablePost 
                        WHERE Users_ID=@ID
                        ORDER BY Date_post ASC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", Userid);

            using var reader = await command.ExecuteReaderAsync();

            while (reader.Read()) {
                ContentElement post = new ContentElement();
                post.ID = Convert.ToInt32(reader["ID"]);
                post.dateTime = Convert.ToDateTime(reader["Date_post"]);
                post.NamePost = reader["name_post"].ToString();
                post.AboutPost = reader["About_post"].ToString();
                post.TextPost = reader["Text_post"].ToString();
                post.ScriptPost=reader["Scencens_post"].ToString();
                post.ViewMediaPost = reader["ViewMedia_post"].ToString();
                post.FileURL=reader["Files"].ToString();
                post.IsPublished = Convert.ToBoolean(reader["Published"]);
                post.IsApproved= Convert.ToBoolean(reader["Approved"]);
                postList.Add(post);
            }
            return postList;
        }
        /// <summary>
        /// Ассинхроное добавление в базу данных поста
        /// </summary>
        /// <param name="NewPost">Пост который должен будет добавлен в Базу данных</param>
        public async void AddAsyncPost(ContentElement NewPost)
        {
            try
            {
                int UserID = ((App)Application.Current).userSession.Id;
                await using var connection = await db.GetConnectionAsync();
                string query = @"INSERT INTO TablePost Users_ID, Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Files, Published, Approved
                            VALUES @ID, @Date_post, @name_post, @About_post, @Text_post, @Scencens_post, @ViewMedia_post, @Files, @Published, @Approved";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ID", UserID);
                command.Parameters.AddWithValue("@Date_post", NewPost.dateTime);
                command.Parameters.AddWithValue("@name_post", NewPost.NamePost);
                command.Parameters.AddWithValue("@About_post", NewPost.AboutPost);
                command.Parameters.AddWithValue("@Text_post", NewPost.TextPost);
                command.Parameters.AddWithValue("@Scencens_post", NewPost.ScriptPost);
                command.Parameters.AddWithValue("@ViewMedia_post", NewPost.ViewMediaPost);
                command.Parameters.AddWithValue("@Files", NewPost.FileURL);
                command.Parameters.AddWithValue("@Published", NewPost.IsPublished);
                command.Parameters.AddWithValue("@Approved", NewPost.IsApproved);

                var count = await command.ExecuteNonQueryAsync();
                if (count == 0)
                {
                    ((App)Application.Current).log.Warn("Добавить пост не удалось! Изменилось 0 строк!");
                    throw new PersonalException("Добавить пост не удалось!");
                }
            }catch (Exception ex) {
                ((App)Application.Current).log.Error(ex.ToString());
                throw new PersonalException("Добавить пост не удалось. Причина в логах.");
            }
        }
        /// <summary>
        /// Удаление выбранного поста из базы данных
        /// </summary>
        /// <param name="postId">ID поста, который подлежит удалению</param>
        public async void DeleteAsyncPost(int postId)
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
                    ((App)Application.Current).log.Warn("Добавить пост не удалось! Изменилось 0 строк!");
                    throw new PersonalException("Добавить пост не удалось!");
                }
            }
            catch (Exception ex)
            {
                ((App)Application.Current).log.Error(ex.ToString());
                throw new PersonalException("Удалить пост не удалось. Причина в логах.");
            }
        }
        /// <summary>
        /// Обновление существеющих постов в базе данных
        /// </summary>
        /// <param name="UpdatePost">Пост подлежащий обновлению</param>
        public async void UpdateAsyncPost(ContentElement UpdatePost)
        {
            try
            {
                int UserID = ((App)Application.Current).userSession.Id;
                await using var connection = await db.GetConnectionAsync();
                string query = @"UPDATE INTO TablePost Date_post, name_post, About_post, Text_post, Scencens_post, ViewMedia_post, Files, Published, Approved
                                VALUES @Date_post, @name_post, @About_post, @Text_post, @Scencens_post, @ViewMedia_post, @Files, @Published, @Approved
                                WHERE ID=@postID AND Users_ID=@UsersID";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@postID", UpdatePost.ID);
                command.Parameters.AddWithValue("@UsersID", UserID);
                command.Parameters.AddWithValue("@Date_post", UpdatePost.dateTime);
                command.Parameters.AddWithValue("@name_post", UpdatePost.NamePost);
                command.Parameters.AddWithValue("@About_post", UpdatePost.AboutPost);
                command.Parameters.AddWithValue("@Text_post", UpdatePost.TextPost);
                command.Parameters.AddWithValue("@Scencens_post", UpdatePost.ScriptPost);
                command.Parameters.AddWithValue("@ViewMedia_post", UpdatePost.ViewMediaPost);
                command.Parameters.AddWithValue("@Files", UpdatePost.FileURL);
                command.Parameters.AddWithValue("@Published", UpdatePost.IsPublished);
                command.Parameters.AddWithValue("@Approved", UpdatePost.IsApproved);

                var count = await command.ExecuteNonQueryAsync();
                if (count == 0)
                {
                    ((App)Application.Current).log.Warn("Обновить пост не удалось! Изменилось 0 строк!");
                    throw new PersonalException("Обновить пост не удалось!");
                }
            }
            catch (Exception ex)
            {
                ((App)Application.Current).log.Error(ex.ToString());
                throw new PersonalException("Обновить пост не удалось. Причина в логах.");
            }
        }
    }
}
