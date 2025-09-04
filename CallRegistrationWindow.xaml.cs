using Mobile_Operator.Models;
using Mobile_Operator.Services;
using System;
using System.Windows;

namespace Mobile_Operator
{
    public partial class CallRegistrationWindow : Window
    {
        private readonly Client _client;
        private readonly MobileOperatorService _service;

        public CallRegistrationWindow(Client client, MobileOperatorService service)
        {
            InitializeComponent();
            _client = client;
            _service = service;
            Title = $"Регистрация звонка - {client.Name}";

            // Устанавливаем текущую дату и время
            dpCallDate.SelectedDate = DateTime.Now;
            txtCallTime.Text = DateTime.Now.ToString("HH:mm");
        }

        private void RegisterCall_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
                {
                    MessageBox.Show("Введите корректную длительность звонка (больше 0 минут)");
                    return;
                }

                if (string.IsNullOrEmpty(txtDestination.Text))
                {
                    MessageBox.Show("Введите направление/город звонка");
                    return;
                }

                // Собираем дату и время
                DateTime callDateTime = dpCallDate.SelectedDate ?? DateTime.Now;

                if (!string.IsNullOrEmpty(txtCallTime.Text))
                {
                    if (TimeSpan.TryParse(txtCallTime.Text, out TimeSpan time))
                    {
                        callDateTime = callDateTime.Date + time;
                    }
                }

                _service.RegisterCall(_client.Id, callDateTime, duration,
                    (CallType)cmbCallType.SelectedIndex,
                    txtDestination.Text);

                MessageBox.Show("Звонок зарегистрирован успешно");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации звонка: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
