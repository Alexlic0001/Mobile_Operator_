using Mobile_Operator.Models;
using Mobile_Operator.Services;
using System.Windows;

namespace Mobile_Operator
{
    public partial class PaymentWindow : Window
    {
        private readonly Client _client;
        private readonly MobileOperatorService _service;

        public PaymentWindow(Client client, MobileOperatorService service)
        {
            InitializeComponent();
            _client = client;
            _service = service;
            Title = $"Платеж - {client.Name}";

            // Устанавливаем текущую дату
            dpPaymentDate.SelectedDate = DateTime.Now;

            // Показываем текущий баланс
            txtDescription.Text = $"Пополнение счета. Текущий баланс: {client.Balance:$}$";
        }

        private void RegisterPayment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Введите корректную сумму платежа (больше 0)");
                    return;
                }

                DateTime paymentDate = dpPaymentDate.SelectedDate ?? DateTime.Now;

                _service.RegisterPayment(_client.Id, amount, txtDescription.Text);

                MessageBox.Show($"Платеж на сумму {amount:F2}$ зарегистрирован успешно",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации платежа: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
