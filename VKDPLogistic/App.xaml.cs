using System.Configuration;
using System.Data;
using System.Windows;
using VKDPLogistic.ViewModels.Main;
using VKDPLogistic.Views;

namespace VKDPLogistic
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void StartupApp(object sender, StartupEventArgs e)
        {
            var loginWin = new LoginWindow();
            loginWin.DataContext = new LoginViewModel();
            loginWin.Show();
        }
    }

}
