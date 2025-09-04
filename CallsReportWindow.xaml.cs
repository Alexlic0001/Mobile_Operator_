//using Mobile_Operator.Models;
//using Mobile_Operator.Services;
//using System;
//using System.Linq;
//using System.Windows;

//namespace Mobile_Operator
//{
//    public partial class CallsReportWindow : Window
//    {
//        private readonly Client _client;
//        private readonly MobileOperatorService _service;

//        public CallsReportWindow(Client client, MobileOperatorService service)
//        {
//            InitializeComponent();
//            _client = client;
//            _service = service;
//            Title = $"Отчет по звонкам - {client.Name}";
//            txtYear.Text = DateTime.Now.Year.ToString();
//        }

//        private void ShowReport_Click(object sender, RoutedEventArgs e)
//        {
//            try
//            {
//                int month = cmbMonth.SelectedIndex + 1;
//                int year = int.Parse(txtYear.Text);

//                var calls = _service.GetCallsReport(_client.Id, month, year);
//                dataGridCalls.ItemsSource = calls;

//                decimal totalCost = calls.Sum(c => c.Cost);
//                int totalDuration = calls.Sum(c => c.Duration);

//                MessageBox.Show($"Всего звонков: {calls.Count}\n" +
//                               $"Общая длительность: {totalDuration} мин.\n" +
//                               $"Общая стоимость: {totalCost:C2}",
//                               "Статистика звонков");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Ошибка при загрузке отчета: {ex.Message}");
//            }
//        }
//    }
//}
using Mobile_Operator.Models;
using Mobile_Operator.Services;
using System;
using System.Linq;
using System.Windows;

namespace Mobile_Operator
{
    public partial class CallsReportWindow : Window
    {
        private readonly Client _client;
        private readonly MobileOperatorService _service;

        public CallsReportWindow(Client client, MobileOperatorService service)
        {
            InitializeComponent();
            _client = client;
            _service = service;
            Title = $"Отчет по звонкам - {client.Name}";
            txtYear.Text = DateTime.Now.Year.ToString();
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1; // Устанавливаем текущий месяц
        }

        private void ShowReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbMonth.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите месяц", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int month = cmbMonth.SelectedIndex + 1;

                if (!int.TryParse(txtYear.Text, out int year) || year < 2000 || year > 2100)
                {
                    MessageBox.Show("Введите корректный год (2000-2100)", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var calls = _service.GetCallsReport(_client.Id, month, year);
                dataGridCalls.ItemsSource = calls;

                // Исправляем суммирование для nullable полей
                decimal totalCost = calls.Sum(c => c.Cost ?? 0); // Если Cost == null, используем 0
                int totalDuration = calls.Sum(c => c.Duration ?? 0); // Если Duration == null, используем 0

                MessageBox.Show($"Всего звонков: {calls.Count}\n" +
                               $"Общая длительность: {totalDuration} мин.\n" +
                               $"Общая стоимость: {totalCost:F2}",
                               "Статистика звонков",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отчета: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}