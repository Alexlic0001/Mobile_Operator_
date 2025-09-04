using Mobile_Operator.Services;
using System;
using System.Linq;
using System.Windows;

namespace Mobile_Operator
{
    public partial class PaymentsReportWindow : Window
    {
        private readonly MobileOperatorService _service;

        public PaymentsReportWindow(MobileOperatorService service)
        {
            InitializeComponent();
            _service = service;

            // Устанавливаем даты по умолчанию (текущий месяц)
            DateTime now = DateTime.Now;
            dpStartDate.SelectedDate = new DateTime(now.Year, now.Month, 1);
            dpEndDate.SelectedDate = now;
        }

        private void ShowReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dpStartDate.SelectedDate == null || dpEndDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите даты начала и окончания периода", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DateTime startDate = dpStartDate.SelectedDate.Value;
                DateTime endDate = dpEndDate.SelectedDate.Value;

                if (startDate > endDate)
                {
                    MessageBox.Show("Дата начала не может быть больше даты окончания", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var payments = _service.GetPaymentsReport(startDate, endDate);

                // Проверяем, есть ли данные
                if (payments == null || !payments.Any())
                {
                    MessageBox.Show("За выбранный период платежей не найдено", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    dataGridPayments.ItemsSource = null;
                    return;
                }

                dataGridPayments.ItemsSource = payments;

                decimal totalAmount = payments.Sum(p => p.Amount);

                MessageBox.Show($"Всего платежей: {payments.Count}\n" +
                               $"Общая сумма: {totalAmount:F2}$",
                               "Статистика платежей",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}