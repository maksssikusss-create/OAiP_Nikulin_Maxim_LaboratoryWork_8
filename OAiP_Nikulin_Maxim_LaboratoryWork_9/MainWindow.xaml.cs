using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OAiP_Nikulin_Maxim_LaboratoryWork_9.Helpers;
using OAiP_Nikulin_Maxim_LaboratoryWork_9.Models;
using OAiP_Nikulin_Maxim_LaboratoryWork_9.Strategies;

namespace OAiP_Nikulin_Maxim_LaboratoryWork_9
{
    public partial class MainWindow : Window
    {
        private Context _context;
        private int[] _sortedArray;
        private string _outputContent = "";

        public MainWindow()
        {
            InitializeComponent();
            _context = new Context();

            SliderSize.ValueChanged += (s, e) => TxtSize.Text = SliderSize.Value.ToString();
            TxtSize.TextChanged += (s, e) =>
            {
                if (int.TryParse(TxtSize.Text, out int val))
                {
                    double min = SliderSize.Minimum;
                    double max = SliderSize.Maximum;
                    SliderSize.Value = Math.Max(min, Math.Min(max, val));
                }
            };
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtSize.Text, out int size) || size <= 0)
            {
                MessageBox.Show("Введите корректный размер массива", "Ошибка");
                return;
            }

            Context.Array = FileHelper.GenerateRandomArray(size, 0, 100);
            _context = new Context(GetCurrentStrategy());

            TxtOutput.Text = $"Исходный массив: {string.Join(", ", Context.Array)}\n";
            _outputContent = TxtOutput.Text;
            ClearStats();
        }

        private void BtnLoadFile_Click(object sender, RoutedEventArgs e)
        {
            int[] data;
            if (FileHelper.ReadFile(out data) && data != null)
            {
                _context = new Context(GetCurrentStrategy());
                TxtOutput.Text = $"Исходный массив: {string.Join(", ", data)}\n";
                _outputContent = TxtOutput.Text;
                ClearStats();
            }
        }

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            if (Context.Array == null || Context.Array.Length == 0)
            {
                MessageBox.Show("Сначала сгенерируйте или загрузите массив!", "Внимание");
                return;
            }

            var strategy = GetCurrentStrategy();
            _context = new Context(strategy);

            TxtOutput.Text = _outputContent;
            TxtOutput.Text += $"\n--- {strategy.GetName()} ---\n";

            try
            {
                _sortedArray = _context.ExecuteAlgorithm(
                    descending: true,
                    visualize: true,
                    output: TxtOutput);

                if (_sortedArray != null)
                {
                    UpdateStats();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сортировки: {ex.Message}", "Ошибка");
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TxtOutput.Clear();
            _outputContent = "";
            Context.Array = null;
            _sortedArray = null;
            ClearStats();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_context.CurrentStrategy == null)
            {
                MessageBox.Show("Сначала выполните сортировку!", "Внимание");
                return;
            }

            if (FileHelper.SaveFile(TxtOutput.Text, _sortedArray, _context.CurrentStrategy,
                _context.CurrentStrategy.Comparisons,
                _context.CurrentStrategy.Permutations,
                _context.CurrentStrategy.ExecutionTime))
            {
                MessageBox.Show("Файл сохранён успешно!", "Успех");
            }
        }

        private void BtnAnalysis_Click(object sender, RoutedEventArgs e)
        {
            // 1. Создаем окно анализа
            var analysisWindow = new Window
            {
                Title = "Анализ производительности",
                Width = 1100,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            var mainPanel = new StackPanel { Margin = new Thickness(15) };

            // 2. Кнопка "Назад"
            var backButton = new Button
            {
                Content = "Назад",
                Width = 80,
                Height = 30,
                Margin = new Thickness(0, 0, 0, 15),
                HorizontalAlignment = HorizontalAlignment.Left,
                Background = new SolidColorBrush(Color.FromRgb(96, 103, 110)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };
            backButton.Click += (s, args) => analysisWindow.Close();
            mainPanel.Children.Add(backButton);

            // 3. Создаем DataGrid для таблицы
            var dataGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                CanUserAddRows = false,
                IsReadOnly = true,
                Margin = new Thickness(0, 0, 0, 15),
                Height = 150,
                RowHeight = 40,
                HeadersVisibility = DataGridHeadersVisibility.Column
            };

            // Добавляем колонки
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Количество элементов",
                Binding = new System.Windows.Data.Binding("Size"),
                Width = new DataGridLength(150)
            });

            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Пирамидальная сортировка (HeapSort)",
                Binding = new System.Windows.Data.Binding("HeapSortData"),
                Width = new DataGridLength(350)
            });

            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Распределительная (FlashSort)",
                Binding = new System.Windows.Data.Binding("FlashSortData"),
                Width = new DataGridLength(350)
            });

            // 4. Генерируем данные для таблицы
            int[] sizes = new int[] { 10, 100, 150 };
            var analysisData = new List<AnalysisRowData>();

            foreach (int size in sizes)
            {
                var testData = FileHelper.GenerateRandomArray(size, 0, 1000);

                var heapSort = new HeapSortStrategy();
                var heapArray = (int[])testData.Clone();
                heapSort.Algorithm(heapArray, true, false, null);

                var flashSort = new FlashSortStrategy();
                var flashArray = (int[])testData.Clone();
                flashSort.Algorithm(flashArray, true, false, null);

                string heapData = $"С: {heapSort.Comparisons} П: {heapSort.Permutations} В: {heapSort.ExecutionTime}";
                string flashData = $"С: {flashSort.Comparisons} П: {flashSort.Permutations} В: {flashSort.ExecutionTime}";

                analysisData.Add(new AnalysisRowData
                {
                    Size = size.ToString(),
                    HeapSortData = heapData,
                    FlashSortData = flashData
                });
            }

            dataGrid.ItemsSource = analysisData;
            mainPanel.Children.Add(dataGrid);

            // 5. Область для текстового анализа
            var analysisTextBlock = new TextBlock
            {
                Text = "Нажмите \"Начать анализ\" для получения подробных выводов...",
                Margin = new Thickness(0, 0, 0, 15),
                TextWrapping = TextWrapping.Wrap,
                FontSize = 12,
                MinHeight = 100
            };

            var analysisScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Height = 300,
                Content = analysisTextBlock
            };

            mainPanel.Children.Add(analysisScroll);

            // 6. Кнопка "Начать анализ"
            var startAnalysisButton = new Button
            {
                Content = "Начать анализ",
                Width = 150,
                Height = 35,
                Margin = new Thickness(0, 10, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Right,
                Background = new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };

            // ✅ Подписываемся на событие Click
            startAnalysisButton.Click += (s, args) =>
            {
                try
                {
                    startAnalysisButton.IsEnabled = false;
                    startAnalysisButton.Content = "Обработка...";

                    // Выполняем полный анализ
                    string fullAnalysis = PerformFullAnalysis();
                    analysisTextBlock.Text = fullAnalysis;

                    startAnalysisButton.IsEnabled = true;
                    startAnalysisButton.Content = "Начать анализ";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при анализе: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    startAnalysisButton.IsEnabled = true;
                    startAnalysisButton.Content = "Начать анализ";
                }
            };

            mainPanel.Children.Add(startAnalysisButton);

            analysisWindow.Content = mainPanel;
            analysisWindow.ShowDialog();
        }

        private IStrategy GetCurrentStrategy()
        {
            if (RbHeap.IsChecked == true)
                return new HeapSortStrategy();
            else
                return new FlashSortStrategy();
        }

        private void UpdateStats()
        {
            if (_context.CurrentStrategy != null)
            {
                LblComparisons.Text = $"Количество сравнений: {_context.CurrentStrategy.Comparisons}";
                LblPermutations.Text = $"Количество перестановок: {_context.CurrentStrategy.Permutations}";
                LblTime.Text = $"Время сортировки: {_context.CurrentStrategy.ExecutionTime}";
            }
        }

        private void ClearStats()
        {
            LblComparisons.Text = "Количество сравнений: 0";
            LblPermutations.Text = "Количество перестановок: 0";
            LblTime.Text = "Время сортировки: 0";
        }

        private string PerformFullAnalysis()
        {
            int[] sizes = new int[] { 10, 100, 150 };
            var results = new List<AnalysisResult>();

            foreach (int size in sizes)
            {
                var testData = FileHelper.GenerateRandomArray(size, 0, 1000);

                var heapSort = new HeapSortStrategy();
                var heapArray = (int[])testData.Clone();
                heapSort.Algorithm(heapArray, true, false, null);

                var flashSort = new FlashSortStrategy();
                var flashArray = (int[])testData.Clone();
                flashSort.Algorithm(flashArray, true, false, null);

                results.Add(new AnalysisResult
                {
                    Size = size,
                    HeapComparisons = heapSort.Comparisons,
                    HeapPermutations = heapSort.Permutations,
                    HeapTime = heapSort.ExecutionTime,
                    FlashComparisons = flashSort.Comparisons,
                    FlashPermutations = flashSort.Permutations,
                    FlashTime = flashSort.ExecutionTime
                });
            }

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("РЕЗУЛЬТАТЫ СРАВНИТЕЛЬНОГО АНАЛИЗА");
            sb.AppendLine("═══════════════════════════════════════════════════\n");

            sb.AppendLine("СРАВНЕНИЯ ЭЛЕМЕНТОВ:");
            foreach (var r in results)
            {
                string better = r.HeapComparisons < r.FlashComparisons ? "HeapSort" :
                               (r.FlashComparisons < r.HeapComparisons ? "FlashSort" : "Равно");
                sb.AppendLine($"   • Размер {r.Size}: Heap = {r.HeapComparisons}, Flash = {r.FlashComparisons} → лучше: {better}");
            }

            sb.AppendLine("\nПЕРЕСТАНОВКИ:");
            foreach (var r in results)
            {
                string better = r.HeapPermutations < r.FlashPermutations ? "HeapSort" :
                               (r.FlashPermutations < r.HeapPermutations ? "FlashSort" : "Равно");
                sb.AppendLine($"   • Размер {r.Size}: Heap = {r.HeapPermutations}, Flash = {r.FlashPermutations} → лучше: {better}");
            }

            sb.AppendLine("\nВРЕМЯ ВЫПОЛНЕНИЯ:");
            foreach (var r in results)
            {
                sb.AppendLine($"   • Размер {r.Size}: Heap = {r.HeapTime}, Flash = {r.FlashTime}");
            }

            sb.AppendLine("\n═══════════════════════════════════════════════════");
            sb.AppendLine("ОБЩИЕ ВЫВОДЫ:");
            sb.AppendLine("═══════════════════════════════════════════════════");

            int heapWinsComp = results.Count(r => r.HeapComparisons < r.FlashComparisons);
            int flashWinsComp = results.Count(r => r.FlashComparisons < r.HeapComparisons);

            sb.AppendLine($"• По сравнениям: HeapSort лучше в {heapWinsComp} из {results.Count} случаев");
            sb.AppendLine($"• FlashSort показывает лучшие результаты на больших массивах");
            sb.AppendLine($"• HeapSort имеет стабильную сложность O(n log n) во всех случаях");
            sb.AppendLine($"• FlashSort эффективен для равномерно распределенных данных");

            return sb.ToString();
        }
    }

    public class AnalysisRowData
    {
        public string Size { get; set; }
        public string HeapSortData { get; set; }
        public string FlashSortData { get; set; }
    }

    public class AnalysisResult
    {
        public int Size { get; set; }
        public int HeapComparisons { get; set; }
        public int HeapPermutations { get; set; }
        public string HeapTime { get; set; }
        public int FlashComparisons { get; set; }
        public int FlashPermutations { get; set; }
        public string FlashTime { get; set; }
    }
}