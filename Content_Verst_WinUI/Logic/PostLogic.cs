using Content_Verst_WinUI.Services;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace Content_Verst_WinUI.Logic
{
    internal class PostLogic
    {
        private PostService service = new(((App)Application.Current).db);
        private FileSystem fileSystem;
        private App app = (App)Application.Current;

        public PostLogic(FileSystem file) { 
            fileSystem = file;
        }
        /// <summary>
        /// Загрузка контент-плана из базы данных
        /// </summary>
        /// <param name="IsPublished">Выбор режима загрузки. Опубликованы ли посты в социальные сети</param>
        /// <returns>Список постов</returns>
        public async Task<List<ContentElement>> GetPostsAsync(bool IsPublished) {
            var posts = await service.GetAllPosts(app.userSession.Id);
            if (IsPublished) { posts = posts.Where(p => p.IsPublished).ToList(); }
            else { posts = posts.Where(p => !p.IsPublished).ToList(); }
            return posts;
        }

        // РАБОТА С ПОСТАМИ
        public async Task AddAsyncPost(ContentElement content)
        {
            if (content == null) {
                app.log.Warn("Ложно срабатывание добавления поста");
                return;
            }
            if (content.FileURL == null)
            {   
                content.ViewMediaPost = "Ничего";
            }
            else {
                content.FileURL = content.dateTime.ToString("yyyyddMM") + "_" + content.FileURL;
            }
            await service.AddAsyncPost(content);
            if (content.FileURL != null)
            {
                await fileSystem.SaveFile(content.FileURL);
            }
        }
        public async Task DeleteAsyncPost(int id)
        {
            if (id >= 0)
            {
                await service.DeleteAsyncPost(id);
                await fileSystem.DeleteFile();
            }
            else {
                app.log.Error("В таблицу попал отрицательный id поста при удаление");
                throw new ValidException("Пост для удаления не найден в памяти");
            }
        }
        public async Task UpdateAsyncPost(ContentElement content) 
        {
            if (content == null)
            {
                app.log.Warn("Ложно срабатывание Обновления поста");
                return;
            }
            if (content.FileURL == null)
            {
                content.ViewMediaPost = "Ничего";
            }
            else
            {
                content.FileURL = content.dateTime.ToString("yyyyddMM") + "_" + content.FileURL;
            }
            await service.UpdateAsyncPost(content);
            if (content.FileURL != null)
            {
                await fileSystem.OverwriteFile(content.FileURL);
            }
            else if (content.FileURL == null) {
                await fileSystem.DeleteFile();
            }
        }
    }
}
