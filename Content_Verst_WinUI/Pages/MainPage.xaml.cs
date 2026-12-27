using Content_Verst_WinUI.Logic;
using Content_Verst_WinUI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;
using static Content_Verst_WinUI.WaitingPage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private PostLogic logicPost;
        private SettingsLogic logicSettings=new();
        private int? editPostId;
        private DateTimeOffset? LocalDate { get; set; } = DateTimeOffset.Now;
        private App app = (App)Application.Current;
        internal FileSystem file = new();

        public MainPage()
        {
            InitializeComponent();
            logicPost = new(file);
            LoadPost();
            LoadSettings();
        }

        /// <summary>
        /// Загрузка постов в Frame
        /// </summary>
        private async void LoadPost() {
            var scroll = PostsTableView.VerticalOffset;
            var PostsList = await logicPost.GetPostsAsync(false);
            PostsTableView.ItemsSource = PostsList;
            PostsTableView.UpdateLayout();
            FindScrollViewer(PostsTableView)?.ChangeView(null, scroll, null);
        }

        /// <summary>
        /// Загрузка настроек аккаунта в Frame
        /// </summary>
        private async void LoadSettings()
        {
            try
            {
                var settings = await logicSettings.GetSettingsAsync();
                VisibleData_CheckBox.IsChecked = settings.Visible_Data;
                ColData.Visibility = settings.Visible_Data ? Visibility.Visible : Visibility.Collapsed;
                VisibleName_CheckBox.IsChecked = settings.Visible_Name;
                ColName.Visibility = settings.Visible_Name ? Visibility.Visible : Visibility.Collapsed;
                VisibleAbout_CheckBox.IsChecked = settings.Visible_About;
                ColAbout.Visibility = settings.Visible_About ? Visibility.Visible : Visibility.Collapsed;
                VisibleText_CheckBox.IsChecked = settings.Visible_Text;
                ColText.Visibility = settings.Visible_Text ? Visibility.Visible : Visibility.Collapsed;
                VisibleScenario_CheckBox.IsChecked = settings.Visible_Scences;
                ColScript.Visibility = settings.Visible_Scences ? Visibility.Visible : Visibility.Collapsed;
                VisibleMedia_CheckBox.IsChecked = settings.Visible_Media;
                ColMedia.Visibility = settings.Visible_Media ? Visibility.Visible : Visibility.Collapsed;
                HasApproved_CheckBox.IsChecked = settings.has_Approved;
                End_Word_textbox.Text = settings.End_Word;
            }
            catch (ServerException ex)
            {
                await app.dialog.ShowErrorDialog(ex.Message, XamlRoot);
            }
            catch (Exception ex) {
                app.log.Error(ex.Message);
            }
        }

        /// <summary>
        /// Функция отвественная за сохранение места нахождение скролла в таблице
        /// </summary>
        private static ScrollViewer? FindScrollViewer(DependencyObject element)
        {
            int count = VisualTreeHelper.GetChildrenCount(element);
            for (int i = 0; i < count; i++)
            {
                if (VisualTreeHelper.GetChild(element, i) is DependencyObject child)
                {
                    if (child is ScrollViewer sv) return sv;
                    var found = FindScrollViewer(child);
                    if (found is not null) return found;
                }
            }
            return null;
        }

        /// <summary>
        /// Обновление таблицы
        /// </summary>
        private async void Update_TablePost_click(object sender, RoutedEventArgs e)
        {
            LoadPost();
            LoadSettings();
        }

        private void Btn_Open_Settings_click(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility = Visibility.Visible;
        }
        private void Btn_Close_Settings_click(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility = Visibility.Collapsed;
        }
        private async void Save_settings(object sender, RoutedEventArgs e)
        {

        }
        
        /// <summary>
        /// Переход в архив
        /// </summary>
        private void Btn_Archive_click(object sender, RoutedEventArgs e)
        {
            Frame?.Navigate(typeof(WaitingPage), typeof(ArchivePage));
        }
        
        /// <summary>
        /// Редактирование постов из таблицы. Вывод панели редактирования
        /// </summary>
        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if(sender is Button btn && btn.Tag is int postID)
            {
                var postsList = PostsTableView.ItemsSource as List<ContentElement>;
                var postEdit = postsList?.FirstOrDefault(p => p.ID == postID);
                if (postEdit != null)
                {
                    //Настройка интерфейса
                    TextBlock_AddEdit_post.Text = "Редактирование поста";
                    PanelAddEdit_post.Visibility = Visibility.Visible;
                    TextPanel.Visibility = Visibility.Collapsed;
                    MediaPanel.Visibility = Visibility.Collapsed;

                    //Вывод данных на экран
                    NamePost.Text = postEdit.NamePost;
                    AboutPost.Text = postEdit.AboutPost;
                    TextPost.Text = postEdit.TextPost;
                    ScenarioPost.Text = postEdit.ScriptPost;

                    PostDatePicker.Date = postEdit.dateTime;
                    PostTimePicker.Time = postEdit.dateTime.TimeOfDay;

                    if (postEdit.FileURL != null && postEdit.FileURL!="") { 
                        FileLink.Content = postEdit.FileURL.Substring(9);
                        file.OldNameFile=postEdit.FileURL;
                        FileBox.Visibility = Visibility.Visible;
                        ComboBox_ViewMedia.SelectedItem = postEdit.ViewMediaPost;
                    }
                    else
                    {
                        FileBox.Visibility = Visibility.Collapsed;
                        ComboBox_ViewMedia.SelectedIndex = 0;
                    }

                    AprovedPost_CheckBox.IsChecked=postEdit.IsApproved;
                    ArchivePost_CheckBox.IsChecked=postEdit.IsPublished;

                    editPostId = postID;
                }
                else
                {
                    await app.dialog.ShowErrorDialog("Пост не найден. Обновите таблицу!", this.XamlRoot);
                }
            }
        }

        /// <summary>
        /// Удаление постов из таблицы и вызов функции удаления из базы данных
        /// </summary>
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int postID)
            {
                var postsList = PostsTableView.ItemsSource as List<ContentElement>;
                var postDelete = postsList?.FirstOrDefault(p => p.ID == postID);
                if (postDelete != null)
                {
                    var confirmDialog = new ContentDialog
                    {
                        XamlRoot = this.XamlRoot,
                        Title = "Подтверждение удаления",
                        Content = "Вы уверены, что хотите удалить этот пост?",
                        PrimaryButtonText = "Удалить",
                        CloseButtonText = "Отмена",
                        DefaultButton = ContentDialogButton.Close
                    };

                    var result = await confirmDialog.ShowAsync();
                    if (result == ContentDialogResult.Primary)
                    {
                        try
                        {
                            file.OldNameFile = postDelete.FileURL;
                            await logicPost.DeleteAsyncPost(postID);
                            LoadPost();
                            await app.dialog.ShowInfoDialog("Пост успешно удалён!", this.XamlRoot);
                        }
                        catch (ValidException ex)
                        {
                            await app.dialog.ShowErrorDialog(ex.Message, XamlRoot);
                        }
                        catch (Exception ex) {
                            app.log.Error(ex.Message);
                        }
                    }
                }
                else
                {
                    await app.dialog.ShowErrorDialog("Пост не найден. Обновите таблицу!", this.XamlRoot);
                }
            }
        }

        /// <summary>
        /// Открытие панели добавления/редактирования постов
        /// </summary>
        private void Btn_Add_Post_click(object sender, RoutedEventArgs e)
        {
            PanelAddEdit_post.Visibility = Visibility.Visible;
            editPostId = null;

            TextBlock_AddEdit_post.Text = "Добавление поста";
            PanelAddEdit_post.Visibility = Visibility.Visible;
            TextPanel.Visibility = Visibility.Collapsed;
            MediaPanel.Visibility = Visibility.Collapsed;

            NamePost.Text=null;
            AboutPost.Text = null;
            TextPost.Text = null;
            ScenarioPost.Text = null;

            PostDatePicker.Date = DateTime.Now;
            //PostTimePicker.Time = DateTime.Now;

            FileLink.Content = null;
            FileLink.Tag=null;

            FileBox.Visibility = Visibility.Collapsed;
            ComboBox_ViewMedia.SelectedIndex = 0;
        }
        
        /// <summary>
        /// Скрытие панели добавления/редактирования постов
        /// </summary>
        private void Btn_Close_AddEdit_click(object sender, RoutedEventArgs e)
        {
            PanelAddEdit_post.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Панель внутри панели добавления/редактирования постов, отвечающая за наполнение текстом и сценария
        /// </summary>
        private void Btn_TextPanel_Click(object sender, RoutedEventArgs e)
        {
            if (TextPanel.Visibility == Visibility.Visible)
            {
                TextPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                TextPanel.Visibility = Visibility.Visible;
                MediaPanel.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Панель внутри панели добавления/редактирования постов, отвечающая за медиа наполненность
        /// </summary>
        private void Btn_MediaPanel_Click(object sender, RoutedEventArgs e)
        {
            if (MediaPanel.Visibility == Visibility.Visible)
            {
                MediaPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                MediaPanel.Visibility = Visibility.Visible;
                TextPanel.Visibility = Visibility.Collapsed;
            }
        }
        
        /// <summary>
        /// Открытие файла прикреплённого к посту
        /// </summary>
        private async void FileLink_Click(object sender, RoutedEventArgs e)
        {
            if (sender is HyperlinkButton link && link.Tag is string FileName)
            {
                file.OpenFile(FileName);
            }
            else if (sender is HyperlinkButton linkContent && linkContent.Content is string FileNameContent) {
                DateTime date = PostDatePicker.Date?.DateTime.Date ?? DateTime.Today;
                file.OpenFile(FileNameContent, date);
            }
        }

        /// <summary>
        /// Выбор файла из системы
        /// </summary>
        private async void AttachFile_Click(object sender, RoutedEventArgs e)
        {
            var picker = new FileOpenPicker();
            var hwnd = WindowNative.GetWindowHandle(App.Window);
            InitializeWithWindow.Initialize(picker, hwnd);
            picker.FileTypeFilter.Add(".jpg");
            picker.FileTypeFilter.Add(".png");
            picker.FileTypeFilter.Add(".pdf");
            picker.FileTypeFilter.Add(".docx");
            picker.FileTypeFilter.Add(".doc");
            var result = await picker.PickSingleFileAsync();
            if (result != null)
            {
                app.log.Info("Пользователь выбрал: " + result.Path);
                file.NewPathFile = result.Path;
                FileLink.Content = result.Name;
                FileBox.Visibility = Visibility.Visible;
            }
            else
            {
                app.log.Info("Пользователь отменил выбор файла");
            }
        }

        /// <summary>
        /// Удаление файла из поста
        /// </summary>
        private async void DeleteFile_Click(object sender, RoutedEventArgs e)
        {
            ComboBox_ViewMedia.SelectedIndex = 0;
            FileBox.Visibility = Visibility.Collapsed;
            FileBox.Tag = FileLink.Content;
            FileLink.Content = null;
            file.NewPathFile = null;
        }

        /// <summary>
        /// Кнопка сохранения постов
        /// </summary>
        private async void Btn_SavePost_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var Post = new ContentElement();
                DateTime selectedDate = PostDatePicker.Date?.DateTime.Date ?? DateTime.Today;
                TimeSpan selectedTime = PostTimePicker.Time;
                DateTime newDateTime = selectedDate + selectedTime;
                Post.ID = Convert.ToInt32(editPostId);
                Post.dateTime = newDateTime;
                Post.NamePost = NamePost.Text.Trim();
                Post.AboutPost = AboutPost.Text.Trim();
                Post.TextPost = TextPost.Text.Trim();
                Post.ScriptPost = ScenarioPost.Text.Trim();
                Post.ViewMediaPost = Convert.ToString(ComboBox_ViewMedia.SelectedItem);
                if (FileLink.Content == null) { Post.FileURL = null; }
                else { Post.FileURL = FileLink.Content.ToString(); }
                Post.IsApproved = AprovedPost_CheckBox.IsChecked.GetValueOrDefault();
                Post.IsPublished = ArchivePost_CheckBox.IsChecked.GetValueOrDefault();

                if (editPostId != null && editPostId >= 0)
                {
                    await logicPost.UpdateAsyncPost(Post);
                }
                else if (Btn_SavePost.Tag == null)
                {
                    await logicPost.AddAsyncPost(Post);
                }
                PanelAddEdit_post.Visibility = Visibility.Collapsed;
                LoadPost();
            }
            catch (ServerException ex)
            {
                await app.dialog.ShowErrorDialog(ex.Message, XamlRoot);

            }
            catch (ValidException ex) {
                await app.dialog.ShowErrorDialog(ex.Message, XamlRoot);
            }
            catch (Exception ex)
            {
                app.log.Error(ex.Message);
            }
        }
    }
}