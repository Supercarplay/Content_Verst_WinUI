using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ArchivePage : Page
{
    public ArchivePage()
    {
        InitializeComponent();
    }
    private void Btn_Return_Archive_click(object sender, RoutedEventArgs e)
    {
        this.Frame?.Navigate(typeof(WaitingPage), typeof(MainPage));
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
