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
        /// <param name="NewPost"></param>
        /// <returns></returns>
        public async void AddAsyncPost(ContentElement NewPost)
        {
            
        }
        /// <summary>
        /// Удаление выбранного поста из базы данных
        /// </summary>
        /// <param name="postId">ID поста, который подлежит удалению</param>
        public async void DeleteAsyncPost(int postId)
        {
            
        }
        public async void UpdateAsyncPost(ContentElement UpdatePost)
        {
            
        }
    }
}
