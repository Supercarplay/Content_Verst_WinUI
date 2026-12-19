using Content_Verst_WinUI.Logic;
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
using static Content_Verst_WinUI.WaitingPage;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Content_Verst_WinUI
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class АuthorizationPage : Page
    {
        private AuthServices metod;
        public АuthorizationPage()
        {
            InitializeComponent();
            metod = new(((App)Application.Current).db);
            ReaderData();
        }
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
        

        // Авторизация. Если не понимаете, где что значит и зачем, то не трогать!!!
        // Проходит авторизация при нажатие на кнопку «Вход» с автоматическим сохранением данных на компьютере
        private async void Btn_Authorization_system_Click(object sender, RoutedEventArgs e)
        {
            String Login = Login_User.Text;
            String Password = Password_User.Password;
            Password = metod.HashPassword(Password);
            Btn_Authorization_system.IsEnabled = false;
            Btn_Authorization_system.Content = "Ожидайте";

            try
            {
                int? ID = await metod.Authenticate(Login, Password);
                if (ID is int id)
                {
                    ((App)Application.Current).userSession=new UserSession(id);
                    if (save_data_Auth.IsChecked == true)
                    {
                        metod.writeData(Login, Password_User.Password, true);
                    }
                    else {
                        metod.writeData("", "", false);
                    }
                    this.Frame?.Navigate(typeof(WaitingPage));
                }
                else
                {
                    Warning_AUTH.Visibility = Visibility.Visible;
                    Warning_AUTH.Text = "Неверный логин или пароль!";
                    Btn_Authorization_system.IsEnabled = true;
                    Btn_Authorization_system.Content = "Войти";
                }
            }
            catch (Exception)
            {
                Warning_AUTH.Visibility = Visibility.Visible;
                Btn_Authorization_system.IsEnabled = true;
                Warning_AUTH.Text = "Нет подключения к базе данных! Перезагрузите приложение и попробуйте ещё раз";
                throw;
            }
        }

        private void ReaderData() {
            var data = metod.readData();
            if (data[0] != null && data[1] != null)
            {
                Login_User.Text = data[0];
                Password_User.Password = data[1];
                if (data[2] == "True") {save_data_Auth.IsChecked = true; } else { save_data_Auth.IsChecked = false; }
            }
        }


        // РЕГИСТРАЦИЯ
        private async void Btn_Registration_system_Click(object sender, RoutedEventArgs e)
        {
            string Login=New_Login_User.Text;
            string Password=New_Password_User.Password;
            string PasswordRepeat=New_Password_User_repeat.Password;

            Btn_Registration_system.IsEnabled = false;
            Btn_Registration_system.Content = "Ожидайте";
            // Проверка совпадает ли пароль
            if (Password != PasswordRepeat) {
                Btn_Registration_system.IsEnabled = true;
                Btn_Registration_system.Content = "Зарегистрироваться";
                Warning.Visibility = Visibility.Visible;
                Warning.Text = "Пароли не совпадают!";
            }

            try
            {
                bool IsRegistration = await metod.Registration(Login, Password);
                // Проверка нету ли других пользователей
                if (IsRegistration == false) {
                    Btn_Registration_system.IsEnabled = true;
                    Btn_Registration_system.Content = "Зарегистрироваться";
                    Warning.Visibility = Visibility.Visible;
                    Warning.Text = "Такой пользователь уже есть, попробуйте другое имя пользователя";
                    return;
                }


            }
            catch (Exception)
            {
                Warning_AUTH.Visibility = Visibility.Visible;
                Btn_Authorization_system.IsEnabled = true;
                Warning_AUTH.Text = "Нет подключения к базе данных! Перезагрузите приложение и попробуйте ещё раз";
                throw;
            }
        }
    }
}