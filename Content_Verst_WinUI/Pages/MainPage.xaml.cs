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
        private PostLogic logic=new();
        private int? editPostId;
        private DateTimeOffset? LocalDate { get; set; } = DateTimeOffset.Now;
        private App app = (App)Application.Current;

        public MainPage()
        {
            InitializeComponent();
            LoadPost();
        }

        private async void LoadPost() {
            var scroll = PostsTableView.VerticalOffset;
            var PostsList = await logic.GetPostsAsync(false);
            PostsTableView.ItemsSource = PostsList;
            PostsTableView.UpdateLayout();
            FindScrollViewer(PostsTableView)?.ChangeView(null, scroll, null);
        }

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

        private async void Update_TablePost_click(object sender, RoutedEventArgs e)
        {
            LoadPost();
        }
        private void Btn_Archive_click(object sender, RoutedEventArgs e)
        {
            Frame?.Navigate(typeof(WaitingPage), typeof(ArchivePage));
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
                        FileBox.Visibility = Visibility.Visible;
                        ComboBox_ViewMedia.SelectedItem = postEdit.ViewMediaPost;
                    }
                    else
                    {
                        FileBox.Visibility = Visibility.Collapsed;
                        ComboBox_ViewMedia.SelectedIndex = 0;
                    }

                    editPostId = postID;
                }
                else
                {
                    await ((App)Application.Current).dialog.ShowErrorDialog("Пост не найден. Перезагрузите приложение!", this.XamlRoot);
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
                            await logic.DeleteAsyncPost(postID);
                            LoadPost();
                            await ((App)Application.Current).dialog.ShowInfoDialog("Пост успешно удалён!", this.XamlRoot);
                        }
                        catch {
                            await app.dialog.ShowErrorDialog("Тест", XamlRoot);
                        }
                    }

                }
                else
                {
                    await ((App)Application.Current).dialog.ShowErrorDialog("Пост не найден. Перезагрузите приложение!", this.XamlRoot);
                }
            }
        }
        private void Btn_Add_Post_click(object sender, RoutedEventArgs e)
        {
            PanelAddEdit_post.Visibility = Visibility.Visible;
            editPostId = null;
        }
        private void Btn_Close_AddEdit_click(object sender, RoutedEventArgs e)
        {
            PanelAddEdit_post.Visibility = Visibility.Collapsed;
        }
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
        private async void FileLink_Click(object sender, RoutedEventArgs e)
        {
            if (sender is HyperlinkButton link && link.Tag is string FileName)
            {
                logic.OpenFile(FileName);
            }
            else if (sender is HyperlinkButton linkContent && linkContent.Content is string FileNameContent) {
                DateTime date = PostDatePicker.Date?.DateTime.Date ?? DateTime.Today;
                logic.OpenFile(FileNameContent, date);
            }
        }


        private async void AttachFile_Click(object sender, RoutedEventArgs e)
        {

        }

        private async void DeleteFile_Click(object sender, RoutedEventArgs e)
        {
            ComboBox_ViewMedia.SelectedIndex = 0;
            FileBox.Visibility = Visibility.Collapsed;
        }
        private async void Btn_SavePost_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (editPostId != null && editPostId >= 0)
                {
                    var updatePost = new ContentElement();
                    DateTime selectedDate = PostDatePicker.Date?.DateTime.Date ?? DateTime.Today;
                    TimeSpan selectedTime = PostTimePicker.Time;
                    DateTime newDateTime = selectedDate + selectedTime;
                    updatePost.ID = Convert.ToInt32(editPostId);
                    updatePost.dateTime = newDateTime;
                    updatePost.NamePost = NamePost.Text;
                    updatePost.AboutPost = AboutPost.Text;
                    updatePost.TextPost = TextPost.Text;
                    updatePost.ScriptPost = ScenarioPost.Text;
                    updatePost.ViewMediaPost = Convert.ToString(ComboBox_ViewMedia.SelectedItem);
                    updatePost.IsApproved = AprovedPost_CheckBox.IsChecked.GetValueOrDefault();
                    updatePost.IsPublished = ArchivePost_CheckBox.IsChecked.GetValueOrDefault();
                    await logic.UpdateAsyncPost(updatePost);
                    PanelAddEdit_post.Visibility = Visibility.Collapsed;
                    LoadPost();
                }
                else if (Btn_SavePost.Tag == null)
                {

                }
            }
            catch (ServerException ex)
            {
                await app.dialog.ShowErrorDialog(ex.Message, XamlRoot);
            }
            catch (Exception ex) {
                app.log.Error(ex.Message);
            }
        }
    }
}