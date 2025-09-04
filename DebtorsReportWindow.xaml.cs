using Mobile_Operator.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace Mobile_Operator
{
    public partial class DebtorsReportWindow : Window
    {
        public DebtorsReportWindow(List<Client> debtors)
        {
            InitializeComponent();
            dataGridDebtors.ItemsSource = debtors;

            Title = $"Список должников ({debtors.Count} клиентов)";
        }
    }
}
