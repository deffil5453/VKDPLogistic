using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VKDPLogistic.Models;
using VKDPLogistic.Services;
using VKDPLogistic.ViewModels.Command;
using VKDPLogistic.Views;

namespace VKDPLogistic.ViewModels.Main
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private AuthService authService;
        private string _login;
        private string _errorMessage;

        public string Login
        {
            get { return _login; }
            set { _login = value; OnPropertyChanged("Login"); }
        }

        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { _errorMessage = value; OnPropertyChanged("ErrorMessage"); }
        }

        public ICommand LoginCommand { get; set; }

        public LoginViewModel()
        {
            authService = new AuthService();
            LoginCommand = new ProgramCommand(OnLoginClicked);
        }

        private void OnLoginClicked(object parameter)
        {
            PasswordBox passwordBox = parameter as PasswordBox;

            if (string.IsNullOrEmpty(Login))
            {
                ErrorMessage = "Введите логин";
                return;
            }
            if (passwordBox == null || string.IsNullOrEmpty(passwordBox.Password))
            {
                ErrorMessage = "Введите пароль";
                return;
            }

            string password = passwordBox.Password;
            User authenticatedUser = authService.Authenticate(Login, password);

            if (authenticatedUser != null)
            {
                bool isAdmin = false;
                if (authenticatedUser.Role != null)
                {
                    if (authenticatedUser.Role.RoleName == "Администратор")
                    {
                        isAdmin = true;
                    }
                }

                MainWindow mainWindow = new MainWindow();
                mainWindow.DataContext = new MainViewModel(Login, isAdmin);
                mainWindow.Show();

                Window windowToClose = null;
                foreach (Window w in Application.Current.Windows)
                {
                    if (w is LoginWindow)
                    {
                        windowToClose = w;
                        break;
                    }
                }
                if (windowToClose != null)
                {
                    windowToClose.Close();
                }
            }
            else
            {
                ErrorMessage = "Неверный логин или пароль, либо учётная запись заблокирована";
            }
        }
    }
}
