//using System.Configuration;
//using System.Data;
//using System.Windows;

//namespace Mobile_Operator
//{
//    /// <summary>
//    /// Interaction logic for App.xaml
//    /// </summary>
//    public partial class App : Application
//    {
//    }

//}
using System;
using System.Windows;

namespace Mobile_Operator
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            base.OnStartup(e);
            // Сначала показываем окно логина
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            if (loginWindow.ShowDialog() == true)
            {
                // Если аутентификация успешна, показываем главное окно
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
            }
            else
            {
                // Если аутентификация не удалась, закрываем приложение
                this.Shutdown();
            }
        }
    }
}