using Content_Verst_WinUI.Services;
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
        private readonly Database _db = new Database();  // ← Database вместо DatabaseService
        private int _currentUserId;
        private const string NetworkFolderPath = @"\\10.19.0.160\obmen\Program\"; // путь к серверной папке
        private StorageFile selectedFileForUpload; // Новый выбранный файл
        private string oldFileName;                // Имя файла, которое было в базе до редактирования (аналог HistoryFileEditPost)
        private bool isFileDeleted = false; // Удаляется ли файл?


        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is int userId)
            {
                _currentUserId = userId;
                LoadSettingsToUI();
                LoadPosts();
            }
        }
        public DateTimeOffset? LocalDate { get; set; } = DateTimeOffset.Now;

        public MainPage()
        {
            this.InitializeComponent();
            LoadSettingsToUI();
            LoadPosts();
        }
        private async void LoadSettingsToUI()
        {
            // 1. Загружаем из БД в память
            await Settings.LoadAsync(_currentUserId, _db);

            // 2. Применяем из памяти к UI элементам (подставь свои реальные x:Name чекбоксов)
            VisibleData_CheckBox.IsChecked = Settings.Current.Visible_Data;
            VisibleName_CheckBox.IsChecked = Settings.Current.Visible_Name;
            VisibleAbout_CheckBox.IsChecked = Settings.Current.Visible_About;
            VisibleText_CheckBox.IsChecked = Settings.Current.Visible_Text;
            VisibleScenario_CheckBox.IsChecked = Settings.Current.Visible_Scences;
            VisibleMedia_CheckBox.IsChecked = Settings.Current.Visible_Media;
            HasApproved_CheckBox.IsChecked = Settings.Current.has_Approved;
            End_Word_textbox.Text = Settings.Current.End_Word;

            //HasApproved_CheckBox.IsChecked = Settings.Current.has_Approved;

            ApplyVisibilityToGrid();
        }

        private async void CheckedSettingsApproved()
        {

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
        }
        private void Btn_Archive_click(object sender, RoutedEventArgs e)
        {
            var navData = new NavigationData
            {
                TargetPage = typeof(ArchivePage),
                UserId = _currentUserId
            };
            this.Frame?.Navigate(typeof(WaitingPage), navData);
        }
        private void Btn_Open_Settings_click(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility= Visibility.Visible;
        }
        private void Btn_Close_Settings_click(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility = Visibility.Collapsed;
        }
        private async void Save_settings(object sender, RoutedEventArgs e)
        {
            SettingsContainer.Visibility = Visibility.Collapsed;
            try
            {
                // 1. Собираем данные с UI и обновляем объект в памяти
                Settings.UpdateFromUI(
                    VisibleData_CheckBox.IsChecked ?? false,
                    VisibleName_CheckBox.IsChecked ?? false,
                    VisibleAbout_CheckBox.IsChecked ?? false,
                    VisibleText_CheckBox.IsChecked ?? false,
                    VisibleScenario_CheckBox.IsChecked ?? false,
                    VisibleMedia_CheckBox.IsChecked ?? false
                );

                // 2. Сохраняем в БД через менеджер
                await Settings.SaveAsync(_db);

                // 3. Применяем изменения к интерфейсу сразу
                ApplyVisibilityToGrid();
            }
            catch (Exception ex)
            {
                await ShowErrorDialog($"Ошибка сохранения настроек: {ex.Message}");
            }
        }

        // Метод, который скрывает/показывает колонки в зависимости от настроек
        private void ApplyVisibilityToGrid()
        {
            var settings = Settings.Current;

            //Col_Date.Width = settings.Visible_Data ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            //Col_Name.Width = settings.Visible_Name ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            //Col_About.Width = settings.Visible_About ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            //Col_Text.Width = settings.Visible_Text ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            //Col_Scenario.Width = settings.Visible_Scences ? new GridLength(1, GridUnitType.Star) : new GridLength(0); // Обрати внимание: в модели свойство называется Visible_Scences
            //Col_Media.Width = settings.Visible_Media ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int postId)
            {
                // 1. Находим пост в текущем списке
                var posts = PostsListView.ItemsSource as List<PostItem>;
                var postToEdit = posts?.FirstOrDefault(p => p.ID == postId);

                if (postToEdit != null)
                {
                    // 2. Заполняем поля
                    NamePost.Text = postToEdit.name_post;
                    AboutPost.Text = postToEdit.About_post;
                    TextPost.Text = postToEdit.Text_post;
                    ScenarioPost.Text = postToEdit.Scenario_post;
                    AprovedPost_CheckBox.IsChecked = postToEdit.Approved;

                    // ВРЕМЯ
                    PostDatePicker.Date = postToEdit.Date_post;
                    PostTimePicker.Time = postToEdit.Date_post.TimeOfDay;

                    ComboBox_ViewMedia.SelectedItem = postToEdit.ViewMedia_post;

                    // 3. Восстанавливаем файл
                    if (!string.IsNullOrEmpty(postToEdit.Files))
                    {
                        FileLink.Content = postToEdit.Files;
                        FileLink.Tag = postToEdit.Files; // КРИТИЧЕСКИ ВАЖНО!
                        FileLink.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        FileLink.Content = "";
                        FileLink.Tag = "";
                        FileLink.Visibility = Visibility.Collapsed;
                    }

                    oldFileName = postToEdit.Files;

                    if (!string.IsNullOrEmpty(oldFileName))
                    {
                        FileLink.Content = oldFileName;
                        FileLink.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        FileLink.Visibility = Visibility.Collapsed;
                    }

                    // 4. УКАЗЫВАЕМ РЕЖИМ "РЕДАКТИРОВАНИЕ" через Tag
                    Btn_SavePost.Tag = postToEdit.ID;

                    // 5. Настраиваем интерфейс
                    TextBlock_AddEdit_post.Text = "Редактирование поста";
                    PanelAddEdit_post.Visibility = Visibility.Visible;
                    TextPanel.Visibility = Visibility.Collapsed;
                    MediaPanel.Visibility = Visibility.Collapsed;
                }
            }
        }
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем ID поста из Tag кнопки
            if (sender is Button btn && btn.Tag is int postId)
            {
                // Показываем диалог подтверждения
                var confirmDialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Подтверждение удаления",
                    Content = "Вы уверены, что хотите удалить этот пост? Это действие нельзя отменить.",
                    PrimaryButtonText = "Удалить",
                    CloseButtonText = "Отмена",
                    DefaultButton = ContentDialogButton.Close
                };

                var result = await confirmDialog.ShowAsync();

                // Если пользователь нажал "Удалить"
                if (result == ContentDialogResult.Primary)
                {
                    try
                    {
                        var postToDelete = (PostsListView.ItemsSource as List<PostItem>)?.FirstOrDefault(p => p.ID == postId);

                        if (postToDelete != null && !string.IsNullOrEmpty(postToDelete.Files))
                        {
                            try
                            {
                                string cleanNetworkPath = NetworkFolderPath.TrimEnd('\\');
                                string filePath = System.IO.Path.Combine(cleanNetworkPath, postToDelete.Files);

                                if (System.IO.File.Exists(filePath))
                                {
                                    System.IO.File.Delete(filePath);
                                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Файл удалён: {postToDelete.Files}");
                                }
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"[DEBUG] Ошибка удаления файла: {ex.Message}");
                            }
                        }
                        // Удаляем пост из базы
                        await _db.DeletePostAsync(postId);

                        // Обновляем список
                        LoadPosts();

                        // Показываем сообщение об успехе
                        var successDialog = new ContentDialog
                        {
                            XamlRoot = this.XamlRoot,
                            Title = "Успех",
                            Content = "Пост успешно удален!",
                            CloseButtonText = "OK"
                        };
                        await successDialog.ShowAsync();
                    }
                    catch (Exception ex)
                    {
                        await ShowErrorDialog($"Ошибка удаления: {ex.Message}");
                    }
                }
            }
        }
        private void Btn_Add_Post_click(object sender, RoutedEventArgs e)
        {
            // 1. Очищаем все поля
            NamePost.Text = "";
            AboutPost.Text = "";
            TextPost.Text = "";
            ScenarioPost.Text = "";
            AprovedPost_CheckBox.IsChecked = false;

            // 2. Сбрасываем файл
            selectedFileForUpload = null;
            FileLink.Content = "";
            FileLink.Tag = "";
            FileLink.Visibility = Visibility.Collapsed;

            // 3. УКАЗЫВАЕМ РЕЖИМ "ДОБАВЛЕНИЕ" через Tag
            Btn_SavePost.Tag = null;

            // 4. Настраиваем интерфейс
            TextBlock_AddEdit_post.Text = "Добавление поста";
            PanelAddEdit_post.Visibility = Visibility.Visible;
        }
        private void Btn_Close_AddEdit_click(object sender, RoutedEventArgs e) 
        {
            PanelAddEdit_post.Visibility = Visibility.Collapsed;
            NamePost.Text = "";
            AboutPost.Text = "";
            TextPost.Text = "";
            ScenarioPost.Text = "";
            AprovedPost_CheckBox.IsChecked = false;
            selectedFileForUpload = null;
            FileLink.Content = "";
            FileLink.Tag = "";
            FileLink.Visibility = Visibility.Collapsed;
            Btn_SavePost.Tag = null;
            isFileDeleted = false;
            selectedFileForUpload = null;
            oldFileName = null;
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
                    selectedFileForUpload = file;
                    System.Diagnostics.Debug.WriteLine($"✅ Файл выбран: {file.Name}");

                    // Здесь можно обновить UI, например:
                    FileLink.Content = file.Name;
                    //FileLink.Tag = file.Name;
                    FileLink.Visibility = Visibility.Visible;
                    BTN_DeleteFile.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                await ShowErrorDialog($"Ошибка выбора файла: {ex.Message}");
            }
        }

        private async void DeleteFile_Click(object sender, RoutedEventArgs e)
        {
            selectedFileForUpload = null;
            isFileDeleted = true;
            ComboBox_ViewMedia.SelectedIndex = 0;
            FileLink.Visibility = Visibility.Collapsed;
            BTN_DeleteFile.Visibility = Visibility.Collapsed;
        }
        private async void Btn_SavePost_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string mediaType = ComboBox_ViewMedia.SelectedItem?.ToString()?? "Ничего";

                DateTime selectedDate = PostDatePicker.Date?.DateTime.Date ?? DateTime.Today;
                TimeSpan selectedTime = PostTimePicker.Time;
                DateTime finalDateTime = selectedDate.Date + selectedTime;

                // ШАГ 1: Обработка файла (по логике твоего старого приложения)
                bool fileChanged = selectedFileForUpload != null; // Аналог statusFile
                string fileNameToSave = oldFileName;              // По умолчанию оставляем старый

                if (fileChanged)
                {
                    try
                    {
                        // 1. Формируем новое имя: YYYYMMDD_ИмяФайла
                        string datePrefix = finalDateTime.ToString("yyyyMMdd");
                        string newFileName = $"{datePrefix}_{selectedFileForUpload.Name}";

                        // Убираем лишние слеши в конце пути, чтобы Path.Combine работал идеально
                        string cleanNetworkPath = NetworkFolderPath.TrimEnd('\\');

                        // 2. Попытка удалить старый файл (если он был)
                        if (!string.IsNullOrEmpty(oldFileName))
                        {
                            string oldFilePath = System.IO.Path.Combine(cleanNetworkPath, oldFileName);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                try
                                {
                                    System.IO.File.Delete(oldFilePath);
                                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Старый файл удалён: {oldFileName}");
                                }
                                catch (Exception delEx)
                                {
                                    // Игнорируем ошибку удаления (файл может быть занят), просто идём дальше
                                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Не удалось удалить старый файл: {delEx.Message}");
                                }
                            }
                        }

                        // 3. Копируем новый файл на сервер
                        string destServer = System.IO.Path.Combine(cleanNetworkPath, newFileName);

                        // ВАЖНО: В WinUI 3 свойство .Path может быть пустым без прав broadFileSystemAccess.
                        // Если .Path работает - используем File.Copy. Если нет - используем потоки (вариант ниже).
                        using var sourceStream = await selectedFileForUpload.OpenStreamForReadAsync();
                        using var destStream = new System.IO.FileStream(destServer, System.IO.FileMode.Create, System.IO.FileAccess.Write);
                        await sourceStream.CopyToAsync(destStream);

                        // Обновляем имя для сохранения в базу
                        fileNameToSave = newFileName;

                        System.Diagnostics.Debug.WriteLine($"[DEBUG] Файл успешно скопирован как: {newFileName}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[DEBUG] Ошибка копирования: {ex.Message}");
                        await ShowErrorDialog($"Не удалось сохранить файл на сервер.\n\nОшибка: {ex.Message}");
                        return; // Прерываем сохранение, раз файл не загрузился
                    }
                }

                if (isFileDeleted)
                {
                    fileNameToSave = null;
                    string cleanNetworkPath = NetworkFolderPath.TrimEnd('\\');
                    string oldFilePath = System.IO.Path.Combine(cleanNetworkPath, oldFileName);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        try
                        {
                            System.IO.File.Delete(oldFilePath);
                            System.Diagnostics.Debug.WriteLine($"[DEBUG] Старый файл удалён: {oldFileName}");
                        }
                        catch (Exception delEx)
                        {
                            // Игнорируем ошибку удаления (файл может быть занят), просто идём дальше
                            System.Diagnostics.Debug.WriteLine($"[DEBUG] Не удалось удалить старый файл: {delEx.Message}");
                        }
                    }
                }

                if (mediaType == "Ничего" && fileNameToSave != null) {
                    mediaType = "Файл";
                }

                // ШАГ 2: Проверка режима (Добавление или Редактирование)
                if (Btn_SavePost.Tag is int postId && postId > 0)
                {
                    // === РЕЖИМ РЕДАКТИРОВАНИЯ ===
                    var updatedPost = new PostItem
                    {
                        ID = postId,
                        Date_post = finalDateTime,
                        name_post = NamePost.Text,
                        About_post = AboutPost.Text,
                        Text_post = TextPost.Text,
                        Scenario_post = ScenarioPost.Text,
                        ViewMedia_post = mediaType,
                        Files = fileNameToSave,
                        Approved = AprovedPost_CheckBox.IsChecked ?? false
                    };

                    await _db.UpdatePostAsync(updatedPost);
                }
                else
                {
                    // === РЕЖИМ ДОБАВЛЕНИЯ ===
                    var newPost = new PostItem
                    {
                        UserID = _currentUserId,
                        Date_post = finalDateTime,
                        name_post = NamePost.Text,
                        About_post = AboutPost.Text,
                        Text_post = TextPost.Text,
                        Scenario_post = ScenarioPost.Text,
                        ViewMedia_post = mediaType,
                        Files = fileNameToSave,
                        Approved = AprovedPost_CheckBox.IsChecked ?? false,
                        Published = false
                    };

                    await _db.AddPostAsync(newPost);
                }

                // ШАГ 3: Очистка и обновление
                Btn_Close_AddEdit_click(null, null);
                LoadPosts();
                selectedFileForUpload = null;
                oldFileName = null;
                isFileDeleted = false;

                // Показываем успешное сообщение
                var successDialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Успех",
                    Content = "Пост успешно сохранен!",
                    CloseButtonText = "OK"
                };
                await successDialog.ShowAsync();
            }
            catch (Exception ex)
            {
                await ShowErrorDialog($"Ошибка сохранения: {ex.Message}");
            }
        }
    }
}