//using Mobile_Operator.Models;
//using System.Windows;


//namespace Mobile_Operator
//{
//    public partial class ClientWindow : Window
//    {
//        public Client EditedClient { get; private set; }

//        public ClientWindow(Client client)
//        {
//            InitializeComponent();
//            EditedClient = (Client)client.Clone();
//            DataContext = EditedClient;
//        }

//        private void ButtonOk_Click(object sender, RoutedEventArgs e)
//        {
//            DialogResult = true;
//        }

//        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
//        {
//            DialogResult = false;
//        }
//    }
//}
using Mobile_Operator.Models;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Mobile_Operator
{
    public partial class ClientWindow : Window
    {
        public Client EditedClient { get; private set; }

        public ClientWindow(Client client)
        {
            InitializeComponent();
            EditedClient = client;
            DataContext = EditedClient;

            // Загружаем тарифы в комбобокс
            LoadTariffs();
        }

        private void LoadTariffs()
        {
            try
            {
                using (var context = new EntityContext())
                {
                    var tariffs = context.Tariffs.ToList();
                    comboBoxTariff.ItemsSource = tariffs;

                    // Автоматически выбираем текущий тариф клиента
                    if (EditedClient.TariffId > 0)
                    {
                        comboBoxTariff.SelectedValue = EditedClient.TariffId;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тарифов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Принудительно обновляем привязки данных
                textBoxName.GetBindingExpression(TextBox.TextProperty).UpdateSource();
                textBoxPhone.GetBindingExpression(TextBox.TextProperty).UpdateSource();
                textBoxBalance.GetBindingExpression(TextBox.TextProperty).UpdateSource();
                textBoxCreditMinutes.GetBindingExpression(TextBox.TextProperty).UpdateSource();
                checkBoxDebt.GetBindingExpression(CheckBox.IsCheckedProperty).UpdateSource();
                comboBoxTariff.GetBindingExpression(ComboBox.SelectedValueProperty).UpdateSource();

                // Проверяем, что выбран тариф
                if (comboBoxTariff.SelectedValue == null)
                {
                    MessageBox.Show("Пожалуйста, выберите тариф!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Логирование данных
                Debug.WriteLine("=== ДАННЫЕ ИЗ CLIENTWINDOW ===");
                Debug.WriteLine($"Имя: {EditedClient.Name}");
                Debug.WriteLine($"Телефон: {EditedClient.PhoneNumber}");
                Debug.WriteLine($"Баланс: {EditedClient.Balance}");
                Debug.WriteLine($"CreditMinutes: {EditedClient.CreditMinutes}");
                Debug.WriteLine($"HasDebt: {EditedClient.HasDebt}");
                Debug.WriteLine($"TariffId: {EditedClient.TariffId}");

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}