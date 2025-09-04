using System;
using System.Windows;

namespace Mobile_Operator
{
    public partial class LoginWindow : Window
    {
        private const string CorrectUsername = "Admin";
        private const string CorrectPassword = "1"; // Можно изменить на нужный пароль

        public LoginWindow()
        {
            InitializeComponent();
            txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (username == CorrectUsername && password == CorrectPassword)
            {
                // Открываем главное окно вместо простого закрытия
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                
                // Закрываем окно логина
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtPassword.Password = "";
                txtPassword.Focus();
            }
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }
    }
}