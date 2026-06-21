using System;
using System.Diagnostics;
using System.Windows.Controls;
using OAiP_Nikulin_Maxim_LaboratoryWork_9.Models;

namespace OAiP_Nikulin_Maxim_LaboratoryWork_9.Strategies
{
    public class FlashSortStrategy : IStrategy
    {
        public int Comparisons { get; private set; }
        public int Permutations { get; private set; }
        public string ExecutionTime { get; private set; } = "0";

        public string GetName() => "Распределительная сортировка (FlashSort)";

        public int[] Algorithm(int[] mas, bool descending = true, bool visualize = false, TextBox output = null)
        {
            Comparisons = 0;
            Permutations = 0;
            var timer = Stopwatch.StartNew();

            int[] array = (int[])mas.Clone();
            int n = array.Length;

            int k;

            if (visualize && output != null)
            {
                output.Text += $"[{GetName()}] Начата сортировка по {(descending ? "убыванию" : "возрастанию")}\n";
                output.Text += $"Исходный массив: {string.Join(" ", array)}\n\n";
            }

            if (n < 2)
            {
                ExecutionTime = "0 мс";
                return array;
            }

            // Шаг 1: находим min и max
            int min = array[0], max = array[0];
            for (int i = 1; i < n; i++)
            {
                Comparisons += 2;
                if (array[i] < min) min = array[i];
                if (array[i] > max) max = array[i];
            }

            if (min == max)
            {
                ExecutionTime = "0 мс";
                return array;
            }

            // Шаг 2: количество классов (m ≈ 0.43 * n)
            int m = Math.Max(1, (int)(0.43 * n));
            int[] classCount = new int[m];

            double c1 = (double)(m - 1) / (max - min);

            // Шаг 3: подсчет количества элементов в каждом классе
            for (int i = 0; i < n; i++)
            {
                k = (int)(c1 * (array[i] - min));
                k = Clamp(k, 0, m - 1);
                classCount[k]++;
            }

            // Шаг 4: вычисляем границы классов
            int[] classStart = new int[m];
            classStart[0] = 0;
            for (int i = 1; i < m; i++)
            {
                classStart[i] = classStart[i - 1] + classCount[i - 1];
            }

            int[] classStartCopy = (int[])classStart.Clone();

            // Шаг 5: перестановка элементов в классы
            int moved = 0;

            while (moved < n)
            {
                // Находим элемент для перестановки
                int j = 0;
                while (j < n)
                {
                    k = (int)(c1 * (array[j] - min));
                    k = Clamp(k, 0, m - 1);

                    if (classStart[k] <= j && j < classStart[k] + classCount[k])
                    {
                        if (classStart[k] == j)
                        {
                            classStart[k]++;
                        }
                        j++;
                    }
                    else
                    {
                        break;
                    }
                }

                if (j >= n) break;

                k = (int)(c1 * (array[j] - min));
                k = Clamp(k, 0, m - 1);

                int to = classStart[k];

                // Защита от выхода за границы
                if (to >= n) to = n - 1;
                if (to < 0) to = 0;

                if (visualize && output != null)
                {
                    output.Text += $"Перестановка {array[j]} и {array[to]}\n";
                }

                if (j != to)
                {
                    int temp = array[j];
                    array[j] = array[to];
                    array[to] = temp;
                    Permutations++;
                }

                classStart[k]++;
                moved++;
            }

            // Шаг 6: сортировка внутри классов вставками
            for (int i = 0; i < m - 1; i++)
            {
                int start = classStartCopy[i];
                int end = classStartCopy[i + 1];

                if (start < n && end > start)
                {
                    InsertionSort(array, start, Math.Min(end, n), descending, visualize, output);
                }
            }

            // Сортировка последнего класса
            int lastStart = classStartCopy[m - 1];
            if (lastStart < n && lastStart >= 0)
            {
                InsertionSort(array, lastStart, n, descending, visualize, output);
            }

            // Если нужно по возрастанию — разворачиваем
            if (!descending)
                Array.Reverse(array);

            timer.Stop();
            ExecutionTime = timer.ElapsedMilliseconds.ToString() + " мс";

            if (visualize && output != null)
            {
                output.Text += $"\nЗавершено.\n";
                output.Text += $"Сравнений: {Comparisons}\n";
                output.Text += $"Перестановок: {Permutations}\n";
                output.Text += $"Время: {ExecutionTime}\n";
                output.Text += $"Результат: {string.Join(" ", array)}\n\n";
            }

            return array;
        }

        private void InsertionSort(int[] array, int start, int end, bool descending, bool visualize, TextBox output)
        {
            if (start < 0) start = 0;
            if (end > array.Length) end = array.Length;
            if (start >= end) return;

            for (int i = start + 1; i < end; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= start)
                {
                    Comparisons++;
                    if (visualize && output != null)
                        output.Text += $"Сравниваем {array[j]} и {key}\n";

                    bool shouldShift = descending ? (array[j] < key) : (array[j] > key);

                    if (shouldShift)
                    {
                        if (visualize && output != null)
                        {
                            output.Text += $"Перестановка {array[j]} и {key}\n";
                        }
                        array[j + 1] = array[j];
                        Permutations++;
                        j--;
                    }
                    else
                        break;
                }
                array[j + 1] = key;
            }
        }

        private int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}