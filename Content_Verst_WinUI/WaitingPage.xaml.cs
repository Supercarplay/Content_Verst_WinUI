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

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class WaitingPage : Page
{
    public WaitingPage()
    {
        this.InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        // Ждем 1 секунды
        await Task.Delay(1000);

        // Получаем тип целевой страницы из параметра
        if (this.Frame != null)
        {
            var targetPageType = e.Parameter as Type;

            if (targetPageType != null)
            {
                // Переходим на нужную страницу
                this.Frame.Navigate(targetPageType);
            }
            else
            {
                // Если тип не передан, переходим на MainPage по умолчанию
                this.Frame.Navigate(typeof(MainPage));
            }
        }
    }
}
