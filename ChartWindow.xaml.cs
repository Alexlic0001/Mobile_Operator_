using LiveCharts;
using LiveCharts.Wpf;
using Mobile_Operator.Models;
using Mobile_Operator.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Mobile_Operator
{
    public partial class ChartWindow : Window
    {
        private readonly MobileOperatorService _service;
        private readonly List<Call> _allCalls;

        public ChartWindow(MobileOperatorService service)
        {
            InitializeComponent();
            _service = service;
            _allCalls = _service.GetAllCalls().ToList();
        }

        private void ShowChart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_allCalls == null || !_allCalls.Any())
                {
                    MessageBox.Show("Нет данных о звонках для анализа");
                    return;
                }

                switch (cmbChartType.SelectedIndex)
                {
                    case 0:
                        ShowDurationChart();
                        break;
                    case 1:
                        ShowTimeOfDayChart();
                        break;
                    case 2:
                        ShowCitiesChart();
                        break;
                    case 3:
                        ShowClientsChart();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ShowDurationChart()
        {
            var maxDuration = _allCalls.Max(c => c.Duration ?? 0);
            var step = Math.Max(1, maxDuration / 10);

            var ranges = new List<string>();
            var values = new List<double>();

            for (int i = 0; i < 10; i++)
            {
                int min = i * step + 1;
                int max = (i + 1) * step;
                ranges.Add($"{min}-{max} мин");

                int count = _allCalls.Count(c =>
                    c.Duration >= min && c.Duration <= max);
                values.Add(count);
            }

            var chart = new CartesianChart
            {
                Series = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Количество звонков",
                        Values = new ChartValues<double>(values)
                    }
                },
                AxisX = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Длительность звонков",
                        Labels = ranges
                    }
                },
                AxisY = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Количество звонков"
                    }
                }
            };

            chartContainer.Content = chart;
        }

        private void ShowTimeOfDayChart()
        {
            var timeGroups = new Dictionary<string, int>
            {
                {"Ночь (0-6)", 0},
                {"Утро (6-12)", 0},
                {"День (12-18)", 0},
                {"Вечер (18-24)", 0}
            };

            foreach (var call in _allCalls)
            {
                int hour = call.CallDate.Hour;
                if (hour >= 0 && hour < 6)
                    timeGroups["Ночь (0-6)"]++;
                else if (hour >= 6 && hour < 12)
                    timeGroups["Утро (6-12)"]++;
                else if (hour >= 12 && hour < 18)
                    timeGroups["День (12-18)"]++;
                else
                    timeGroups["Вечер (18-24)"]++;
            }

            var chart = new PieChart
            {
                Series = new SeriesCollection(),
                LegendLocation = LegendLocation.Bottom
            };

            foreach (var group in timeGroups)
            {
                chart.Series.Add(new PieSeries
                {
                    Title = group.Key,
                    Values = new ChartValues<int> { group.Value },
                    DataLabels = true,
                    LabelPoint = point => $"{point.Y} ({point.Participation:P1})"
                });
            }

            chartContainer.Content = chart;
        }

        private void ShowCitiesChart()
        {
            var cityStats = _allCalls
                .GroupBy(c => c.Destination)
                .Select(g => new { City = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();

            var chart = new CartesianChart
            {
                Series = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Количество звонков",
                        Values = new ChartValues<double>(cityStats.Select(x => (double)x.Count))
                    }
                },
                AxisX = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Города",
                        Labels = cityStats.Select(x => x.City).ToList()
                    }
                },
                AxisY = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Количество звонков"
                    }
                }
            };

            chartContainer.Content = chart;
        }

        private void ShowClientsChart()
        {
            var clientStats = _allCalls
                .GroupBy(c => c.PhoneNumber)
                .Select(g => new { Phone = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();

            var chart = new CartesianChart
            {
                Series = new SeriesCollection
                {
                    new RowSeries
                    {
                        Title = "Количество звонков",
                        Values = new ChartValues<double>(clientStats.Select(x => (double)x.Count))
                    }
                },
                AxisY = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Абоненты",
                        Labels = clientStats.Select(x => x.Phone).ToList()
                    }
                },
                AxisX = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Количество звонков"
                    }
                }
            };

            chartContainer.Content = chart;
        }
    }
}