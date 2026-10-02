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
    public class NavigationData
    {
        public Type TargetPage { get; set; }
        public int UserId { get; set; }
    }
    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        await Task.Delay(1000);

        if (this.Frame != null)
        {
            if (e.Parameter is NavigationData navData)
            {
                this.Frame.Navigate(navData.TargetPage, navData.UserId);
            }
            else if (e.Parameter is Type targetPageType)
            {
                this.Frame.Navigate(targetPageType);
            }
            else
            {
                this.Frame.Navigate(typeof(MainPage));
            }
        }
    }
}
