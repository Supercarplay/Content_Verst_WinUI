using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Content_Verst_WinUI.Services;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private readonly Database _db = new Database();  // ← Database вместо DatabaseService
        private readonly int _currentUserId = Config.Instance.GetCurrentUserId();

        public MainPage()
        {
            this.InitializeComponent();
            LoadPosts();
        }

        private async void LoadPosts()
        {
            try
            {
                var posts = await _db.GetPostsByUserIdAsync(_currentUserId);
                PostsListView.ItemsSource = posts;
            }
            catch (Exception ex)
            {
                var dialog = new ContentDialog
                {
                    XamlRoot=this.XamlRoot,
                    Title = "Ошибка",
                    Content = $"Не удалось загрузить данные: {ex.Message}",
                    CloseButtonText = "OK"
                };
                await dialog.ShowAsync();
            }
        }
        private async void DeletePost(string postId) 
        {
            
        }

        private void Btn_Archive_click(object sender, RoutedEventArgs e)
        {
            this.Frame?.Navigate(typeof(WaitingPage), typeof(ArchivePage));
        }
        private void Btn_Open_Settings_click(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility= Visibility.Visible;
        }
        private void Btn_Close_Settings_click(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility = Visibility.Collapsed;
        }
        private void Save_settings(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility = Visibility.Collapsed;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private void Btn_Add_Post_click(object sender, RoutedEventArgs e)
        {
            PanelAddEdit_post.Visibility= Visibility.Visible;
            TextBlock_AddEdit_post.Text = "Добавление постов";
        }
        private void Btn_Close_AddEdit_click(object sender, RoutedEventArgs e) 
        {
            PanelAddEdit_post.Visibility = Visibility.Collapsed;
            NamePost.Text="";
            AboutPost.Text = "";
            TextPost.Text = "";
            ScentPost.Text = "";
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
    }
}