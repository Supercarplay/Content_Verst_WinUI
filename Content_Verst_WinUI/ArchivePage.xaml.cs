using Content_Verst_WinUI.Logic;
using Content_Verst_WinUI.Services;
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
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using static Content_Verst_WinUI.WaitingPage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ArchivePage : Page
{
    private readonly Database _db = new Database();  // ← Database вместо DatabaseService
    private int currentUserId;
    private const string NetworkFolderPath = @"\\10.19.0.160\obmen\Program\"; // путь к серверной папке
    private StorageFile selectedFileForUpload; // Новый выбранный файл
    private string oldFileName;                // Имя файла, которое было в базе до редактирования (аналог HistoryFileEditPost)
    private bool isFileDeleted = false;
    public ArchivePage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is int userId)
        {
            currentUserId = userId;
            LoadSettingsToUI();
            LoadPosts();
        }
    }
    private async void LoadSettingsToUI()
    {
        // 1. Загружаем из БД в память
        await Settings.LoadAsync(currentUserId, _db);

        // 2. Применяем из памяти к UI элементам (подставь свои реальные x:Name чекбоксов)
        //VisibleData_CheckBox.IsChecked = Settings.Current.Visible_Data;
        //VisibleName_CheckBox.IsChecked = Settings.Current.Visible_Name;
        //VisibleAbout_CheckBox.IsChecked = Settings.Current.Visible_About;
        //VisibleText_CheckBox.IsChecked = Settings.Current.Visible_Text;
        //VisibleScenario_CheckBox.IsChecked = Settings.Current.Visible_Scences;
        //VisibleMedia_CheckBox.IsChecked = Settings.Current.Visible_Media;
        //HasApproved_CheckBox.IsChecked = Settings.Current.has_Approved;
        //End_Word_textbox.Text = Settings.Current.End_Word;

        ////HasApproved_CheckBox.IsChecked = Settings.Current.has_Approved;

        //ApplyVisibilityToGrid();
    }
    private async void LoadPosts()
    {
        try
        {
            //var posts = await _db.GetPostsByUserIdAsync(currentUserId);
            //PostsListView.ItemsSource = posts;
        }
        catch (Exception ex)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Ошибка",
                Content = $"Не удалось загрузить данные: {ex.Message}",
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }
    }
    private void Btn_Return_Archive_click(object sender, RoutedEventArgs e)
    {
        var navData = new NavigationData
        {
            TargetPage = typeof(MainPage),
            UserId = currentUserId
        };
        this.Frame?.Navigate(typeof(WaitingPage), navData);
    }
    private void Btn_Open_Settings_click(object sender, RoutedEventArgs e)
    {
        SettingsContainer.Visibility = Visibility.Visible;
    }
    private void Btn_Close_Settings_click(object sender, RoutedEventArgs e)
    {
        SettingsContainer.Visibility = Visibility.Collapsed;
    }
    private void Save_settings(object sender, RoutedEventArgs e)
    {
        SettingsContainer.Visibility = Visibility.Collapsed;
    }
}
