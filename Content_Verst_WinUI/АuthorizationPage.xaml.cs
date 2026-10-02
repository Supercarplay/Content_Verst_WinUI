using Content_Verst_WinUI.AuthServices;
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

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class АuthorizationPage : Page
    {
        public АuthorizationPage()
        {
            InitializeComponent();
        }
        private DBAuth metod = new DBAuth();
        private void BTN_TypeofReg_system_click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow.Visibility = Visibility;
            AutorizationWindow.Visibility = Visibility.Collapsed;
        }

        private void BTN_TypeofAuth_system_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow.Visibility = Visibility.Collapsed;
            AutorizationWindow.Visibility = Visibility;
        }
        private async void Btn_Authorization_system_Click(object sender, RoutedEventArgs e)
        {
            String Login = Login_User.Text;
            String Password = Password_User.Password;
            try
            {
                int ID = await metod.GetIDUser(Login, Password);
                if (ID != -1)
                {

                }
                else
                {
                    Warning_AUTH.Visibility = Visibility;
                    Warning_AUTH.Text = "Неверный логин или пароль!";
                }
            }
            catch (Exception ex)
            {
                Warning_AUTH.Visibility = Visibility;
                Warning_AUTH.Text = "Нету подключения к базе данных! Перезагрузите приложение и попробуйте ещё раз";
            }
        }
    }
}
