using LiveCharts;
using LiveCharts.Wpf;
using Mobile_Operator.Models;
using Mobile_Operator.Services;
using System;
using System.Diagnostics;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;


namespace Mobile_Operator
{
    public partial class MainWindow : Window
    {
        private EntityContext _context;
        private MobileOperatorService _operatorService;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                _context = new EntityContext();
                _operatorService = new MobileOperatorService(_context);

                // Проверяем подключение при инициализации
                CheckDatabaseConnection();

                // Загружаем данные асинхронно после полной инициализации окна
                this.Loaded += MainWindow_Loaded;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                // Возможно закрыть приложение или предложить настройки подключения
            }
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                // Простая проверка подключения (синхронно)
                if (!_context.Database.Exists())
                {
                    _context.Database.Create();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                // Проверяем существование таблиц
                if (!TableExists("Clients") || !TableExists("Tariffs"))
                {
                    CreateDatabaseTables();
                }

                // Используем асинхронную загрузку
                await _context.Clients.LoadAsync();

                // Убеждаемся, что присваивание происходит в UI потоке
                Dispatcher.Invoke(() =>
                {
                    dataGridClients.ItemsSource = _context.Clients.Local.ToBindingList();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\n\nInner exception: {ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool TableExists(string tableName)
        {
            try
            {
                var result = _context.Database.SqlQuery<int?>(
                    $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{tableName}'");
                return result.FirstOrDefault() > 0;
            }
            catch
            {
                return false;
            }
        }

        private void CreateDatabaseTables()
        {
            try
            {
                // Сначала создаем таблицу Tariffs
                _context.Database.ExecuteSqlCommand(@"
            CREATE TABLE [dbo].[Tariffs] (
                [Id] INT IDENTITY (1, 1) NOT NULL,
                [Name] NVARCHAR (MAX) NULL,
                [LocalRate] DECIMAL (18, 2) NOT NULL,
                [InternationalRate] DECIMAL (18, 2) NOT NULL,
                [MonthlyFee] DECIMAL (18, 2) NOT NULL,
                [IncludedMinutes] INT NOT NULL,
                [CreditLimit] DECIMAL (18, 2) NOT NULL,
                CONSTRAINT [PK_dbo.Tariffs] PRIMARY KEY CLUSTERED ([Id] ASC)
            );
        ");

                // Затем создаем таблицу Clients с правильным столбцом TariffId
                _context.Database.ExecuteSqlCommand(@"
            CREATE TABLE [dbo].[Clients] (
                [Id] INT IDENTITY (1, 1) NOT NULL,
                [Name] NVARCHAR (MAX) NULL,
                [PhoneNumber] NVARCHAR (MAX) NULL,
                [Balance] DECIMAL (18, 2) NOT NULL,
                [HasDebt] BIT NOT NULL,
                [TariffId] INT NOT NULL,  -- Правильное имя столбца
                [CreditMinutes] INT NOT NULL,
                CONSTRAINT [PK_dbo.Clients] PRIMARY KEY CLUSTERED ([Id] ASC),
                CONSTRAINT [FK_dbo.Clients_dbo.Tariffs_TariffId] FOREIGN KEY ([TariffId]) REFERENCES [dbo].[Tariffs] ([Id])
            );
        ");

                // Остальные таблицы
                _context.Database.ExecuteSqlCommand(@"
            CREATE TABLE [dbo].[Calls] (
                [Id] INT IDENTITY (1, 1) NOT NULL,
                [ClientId] INT NOT NULL,
                [CallDate] DATETIME NOT NULL,
                [Duration] INT NOT NULL,
                [Type] INT NOT NULL,
                [Destination] NVARCHAR (MAX) NULL,
                [Cost] DECIMAL (18, 2) NOT NULL,
                [PhoneNumber] NVARCHAR (MAX) NULL,
                CONSTRAINT [PK_dbo.Calls] PRIMARY KEY CLUSTERED ([Id] ASC),
                CONSTRAINT [FK_dbo.Calls_dbo.Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([Id])
            );

            CREATE TABLE [dbo].[Payments] (
                [Id] INT IDENTITY (1, 1) NOT NULL,
                [ClientId] INT NOT NULL,
                [PaymentDate] DATETIME NOT NULL,
                [Amount] DECIMAL (18, 2) NOT NULL,
                [Description] NVARCHAR (MAX) NULL,
                CONSTRAINT [PK_dbo.Payments] PRIMARY KEY CLUSTERED ([Id] ASC),
                CONSTRAINT [FK_dbo.Payments_dbo.Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([Id])
            );
        ");

                // Добавляем начальные данные
                AddInitialData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания таблиц: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddInitialData()
        {
            try
            {
                // Добавляем тариф
                var tariff = new Tariff
                {
                    Name = "Стандартный",
                    LocalRate = 0.5m,
                    InternationalRate = 2.0m,
                    MonthlyFee = 100m,
                    IncludedMinutes = 100,
                    CreditLimit = 50
                };
                _context.Tariffs.Add(tariff);
                _context.SaveChanges();

                // Добавляем клиентов
                _context.Clients.AddRange(new[]
                {
            new Client {
                Name = "Иван Иванов",
                PhoneNumber = "+79161234567",
                Balance = 200m,
                TariffId = tariff.Id,
                CreditMinutes = 0,
                HasDebt = false
            },
            new Client {
                Name = "Петр Петров",
                PhoneNumber = "+79169876543",
                Balance = 50m,
                HasDebt = true,
                TariffId = tariff.Id,
                CreditMinutes = 50
            },
            new Client {
                Name = "Мария Сидорова",
                PhoneNumber = "+79165544332",
                Balance = 300m,
                TariffId = tariff.Id,
                CreditMinutes = 0,
                HasDebt = false
            }
        });
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления начальных данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //private void btnAddClient_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        var client = new Client();
        //        var window = new ClientWindow(client);

        //        if (window.ShowDialog() == true)
        //        {
        //            _context.Clients.Add(window.EditedClient);
        //            _context.SaveChanges();
        //            dataGridClients.Items.Refresh();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка добавления клиента: {ex.Message}", "Ошибка",
        //            MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}

        private void btnAddClient_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var client = new Client();
                var window = new ClientWindow(client);

                if (window.ShowDialog() == true)
                {
                    // === ДОБАВЬТЕ ЛОГИРОВАНИЕ ЗДЕСЬ ===
                    var newClient = window.EditedClient;
                    Debug.WriteLine("=== ДАННЫЕ ДОБАВЛЯЕМОГО КЛИЕНТА ===");
                    Debug.WriteLine($"Имя: {newClient.Name}");
                    Debug.WriteLine($"Телефон: {newClient.PhoneNumber}");
                    Debug.WriteLine($"Баланс: {newClient.Balance}");
                    Debug.WriteLine($"TariffId: {newClient.TariffId}");
                    Debug.WriteLine($"HasDebt: {newClient.HasDebt}");
                    Debug.WriteLine($"CreditMinutes: {newClient.CreditMinutes}");
                    Debug.WriteLine("================================");

                    // Также можно вывести в MessageBox для немедленного просмотра
                    MessageBox.Show($"Добавляем клиента:\nИмя: {newClient.Name}\nTariffId: {newClient.TariffId}",
                        "Отладочная информация", MessageBoxButton.OK, MessageBoxImage.Information);

                    _context.Clients.Add(newClient);
                    _context.SaveChanges();
                    dataGridClients.Items.Refresh();
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.PropertyName + ": " + x.ErrorMessage);

                MessageBox.Show($"Ошибка валидации: {string.Join("\n", errorMessages)}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException updateEx)
            {
                string errorDetails = GetDetailedErrorMessage(updateEx);
                MessageBox.Show($"Ошибка обновления: {errorDetails}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления клиента: {ex.Message}\n\nInner: {ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetDetailedErrorMessage(Exception ex)
        {
            var sb = new StringBuilder();
            sb.AppendLine(ex.Message);

            Exception inner = ex.InnerException;
            int level = 1;

            while (inner != null)
            {
                sb.AppendLine($"\nВнутреннее исключение (уровень {level}):");
                sb.AppendLine(inner.Message);

                // Для SQL Server исключений получаем дополнительную информацию
                if (inner is System.Data.SqlClient.SqlException sqlEx)
                {
                    sb.AppendLine($"Код ошибки: {sqlEx.Number}");
                    sb.AppendLine($"Процедура: {sqlEx.Procedure}");
                    sb.AppendLine($"Номер строки: {sqlEx.LineNumber}");
                }

                inner = inner.InnerException;
                level++;
            }

            return sb.ToString();
        }

        private void btnEditClient_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridClients.SelectedItem is Client selectedClient)
            {
                var window = new ClientWindow(selectedClient);
                if (window.ShowDialog() == true)
                {
                    // Заменяем вызов Clone на прямое присваивание свойств
                    selectedClient.Name = window.EditedClient.Name;
                    selectedClient.PhoneNumber = window.EditedClient.PhoneNumber;
                    selectedClient.Balance = window.EditedClient.Balance;
                    selectedClient.HasDebt = window.EditedClient.HasDebt;
                    selectedClient.TariffId = window.EditedClient.TariffId;
                    selectedClient.CreditMinutes = window.EditedClient.CreditMinutes;

                    _context.SaveChanges();
                    dataGridClients.Items.Refresh();
                }
            }
        }

        private void btnDeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridClients.SelectedItem is Client selectedClient)
            {
                var result = MessageBox.Show("Удалить клиента?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Clients.Remove(selectedClient);
                    _context.SaveChanges();
                    dataGridClients.Items.Refresh();
                }
            }
        }

        private void btnRegisterCall_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridClients.SelectedItem is Client selectedClient)
            {
                var callWindow = new CallRegistrationWindow(selectedClient, _operatorService);
                callWindow.ShowDialog();
            }
        }

        private void btnRegisterPayment_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridClients.SelectedItem is Client selectedClient)
            {
                var paymentWindow = new PaymentWindow(selectedClient, _operatorService);
                paymentWindow.ShowDialog();
                // Обновляем данные для отображения изменений баланса
                dataGridClients.Items.Refresh();
            }
        }

        private void btnCallsReport_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridClients.SelectedItem is Client selectedClient)
            {
                var reportWindow = new CallsReportWindow(selectedClient, _operatorService);
                reportWindow.Show();
            }
        }

        private void btnPaymentsReport_Click(object sender, RoutedEventArgs e)
        {
            var reportWindow = new PaymentsReportWindow(_operatorService);
            reportWindow.Show();
        }

        private void btnDebtorsReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var debtors = _operatorService.GetDebtors();
                var reportWindow = new DebtorsReportWindow(debtors);
                reportWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении списка должников: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCheckDebt_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridClients.SelectedItem is Client selectedClient)
            {
                try
                {
                    decimal debt = _operatorService.GetClientDebt(selectedClient.Id);
                    MessageBox.Show($"Задолженность клиента: {debt:C2}",
                        "Информация о задолженности", MessageBoxButton.OK,
                        debt > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при получении задолженности: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnShowCharts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var chartWindow = new ChartWindow(_operatorService);
                chartWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия аналитики: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void btnApplyMonthlyFee_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Применить абонентскую плату для всех клиентов?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _operatorService.ApplyMonthlyFee();
                    dataGridClients.Items.Refresh();
                    MessageBox.Show("Абонентская плата применена успешно");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при применении абонентской платы: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _context?.Dispose();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnRecreateDatabase_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Пересоздать базу данных? Все данные будут потеряны! Приложение будет перезапущено.",
                "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Закрываем текущее соединение
                    _context?.Dispose();

                    // Просто удаляем файл базы данных
                    string databasePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "MobileOperatorDB.mdf");
                    string logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "MobileOperatorDB_log.ldf");

                    if (System.IO.File.Exists(databasePath))
                        System.IO.File.Delete(databasePath);
                    if (System.IO.File.Exists(logPath))
                        System.IO.File.Delete(logPath);

                    MessageBox.Show("База данных удалена. Перезапустите приложение.", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Закрываем приложение
                    Application.Current.Shutdown();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка пересоздания БД: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}