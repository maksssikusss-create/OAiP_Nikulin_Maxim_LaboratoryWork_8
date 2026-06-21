using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using OAiP_Nikulin_Maxim_LaboratoryWork_9.Models;

namespace OAiP_Nikulin_Maxim_LaboratoryWork_9.Helpers
{
    public static class FileHelper
    {
        // Пробел как разделитель (по заданию)
        private static readonly char[] Separators = { ' ', '\t', '\n', '\r' };

        public static bool ReadFile(out int[] data)
        {
            data = null;
            var dialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Выберите файл с данными"
            };

            if (dialog.ShowDialog() != true)
                return false;

            try
            {
                string content = File.ReadAllText(dialog.FileName);
                data = content
                    .Split(Separators, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.Parse(s.Trim()))
                    .ToArray();

                Models.Context.Array = data;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения файла: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static bool SaveFile(string content, int[] sortedArray, IStrategy strategy,
            int comparisons, int permutations, string time)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt",
                Title = "Сохранить результат",
                DefaultExt = "txt"
            };

            if (dialog.ShowDialog() != true)
                return false;

            try
            {
                string fullContent = content + "\n";
                fullContent += $"--- Статистика ---\n";
                fullContent += $"Метод: {strategy.GetName()}\n";
                fullContent += $"Сравнений: {comparisons}\n";
                fullContent += $"Перестановок: {permutations}\n";
                fullContent += $"Время: {time}\n";
                fullContent += $"Результат: {string.Join(" ", sortedArray)}\n";

                File.WriteAllText(dialog.FileName, fullContent);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static int[] GenerateRandomArray(int size, int min = 0, int max = 100)
        {
            var random = new Random();
            return Enumerable.Range(0, size)
                .Select(_ => random.Next(min, max + 1))
                .ToArray();
        }
    }
}