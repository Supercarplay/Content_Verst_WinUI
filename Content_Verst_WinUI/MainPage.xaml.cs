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
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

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
        private const string NetworkFolderPath = @"\\10.19.0.160\obmen\Program\";
        private StorageFile _selectedFileForUpload;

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
        private async void Update_TablePost_click(object sender, RoutedEventArgs e)
        {
            LoadPosts();
            var dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Ошибка",
                Content = $"Таблица обновлена!",
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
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
            ScenarioPost.Text = "";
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
            if (sender is HyperlinkButton link && link.Tag is string fileName && !string.IsNullOrEmpty(fileName))
            {
                try
                {
                    // Собираем полный сетевой путь: \\10.1.0.220\Files\имя_файла.pdf
                    string fullPath = NetworkFolderPath + fileName;

                    // Получаем файл по сетевому пути
                    var file = await StorageFile.GetFileFromPathAsync(fullPath);

                    // Открываем файл в приложении по умолчанию (Проводник, Word, Acrobat и т.д.)
                    bool success = await Windows.System.Launcher.LaunchFileAsync(file);

                    if (!success)
                    {
                        await ShowErrorDialog("Не удалось открыть файл. Проверьте права доступа к сети или наличие файла.");
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    await ShowErrorDialog("Отказано в доступе к сетевой папке. Проверьте права доступа.");
                }
                catch (FileNotFoundException)
                {
                    await ShowErrorDialog($"Файл '{fileName}' не найден на сервере.");
                }
                catch (Exception ex)
                {
                    await ShowErrorDialog($"Ошибка: {ex.Message}");
                }
            }
        }

        // Вспомогательный метод для показа ошибок (чтобы не дублировать код)
        private async Task ShowErrorDialog(string message)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Ошибка",
                Content = message,
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }

        private async void AttachFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var picker = new Windows.Storage.Pickers.FileOpenPicker();

                // ✅ Теперь это гарантированно сработает, так как App.MainWindow инициализирован
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App._window);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

                picker.ViewMode = Windows.Storage.Pickers.PickerViewMode.Thumbnail;
                picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.Desktop;
                picker.FileTypeFilter.Add("*");

                var file = await picker.PickSingleFileAsync();

                if (file != null)
                {
                    _selectedFileForUpload = file;
                    System.Diagnostics.Debug.WriteLine($"✅ Файл выбран: {file.Name}");

                    // Здесь можно обновить UI, например:
                    FileLink.Content = file.Name;
                    //FileLink.Tag = file.Name;
                    FileLink.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                await ShowErrorDialog($"Ошибка выбора файла: {ex.Message}");
            }
        }
    }
}