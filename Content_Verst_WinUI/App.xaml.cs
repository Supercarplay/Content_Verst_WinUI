using Content_Verst_WinUI.Services;
using Content_Verst_WinUI.Logic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.UserActivities;
using Content_Verst_WinUI.Pages;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {   
            InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>

        public static Window Window { get; private set; }
        internal Database db = new Database();
        internal UserSession userSession { get; set; }
        internal Logger log = new();
        internal InfoDialog InfoContext;
        
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            InfoContext = new InfoDialog(log);
            Window = new MainWindow();
            var rootFrame=Window.Content as Frame;
            //rootFrame?.Navigate(typeof(WaitingPage), typeof(MainPage));
            rootFrame?.Navigate(typeof(АuthorizationPage));
            log.Info("Приложение запущено");
            Window.Activate();
        }
    }
}
