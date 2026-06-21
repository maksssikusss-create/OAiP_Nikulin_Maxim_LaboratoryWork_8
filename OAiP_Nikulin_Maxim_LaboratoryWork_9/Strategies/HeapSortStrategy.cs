using System;
using System.Diagnostics;
using System.Windows.Controls;
using OAiP_Nikulin_Maxim_LaboratoryWork_9.Models;

namespace OAiP_Nikulin_Maxim_LaboratoryWork_9.Strategies
{
    public class HeapSortStrategy : IStrategy
    {
        public int Comparisons { get; private set; }
        public int Permutations { get; private set; }
        public string ExecutionTime { get; private set; } = "0";

        public string GetName() => "Пирамидальная сортировка (HeapSort)";

        public int[] Algorithm(int[] mas, bool descending = true, bool visualize = false, TextBox output = null)
        {
            Comparisons = 0;
            Permutations = 0;
            var timer = Stopwatch.StartNew();

            int[] array = (int[])mas.Clone();
            int n = array.Length;

            if (visualize && output != null)
            {
                output.Text += $"[{GetName()}] Начата сортировка по {(descending ? "убыванию" : "возрастанию")}\n";
                output.Text += $"Исходный массив: {string.Join(" ", array)}\n\n";
            }

            BuildHeap(array, n, descending, visualize, output);

            for (int heapSize = n; heapSize > 1; heapSize--)
            {
                if (visualize && output != null)
                {
                    output.Text += $"Меняем местами {array[0]} и {array[heapSize - 1]}\n";
                }

                Swap(array, 0, heapSize - 1);
                Permutations++;

                SiftDown(array, 0, heapSize - 1, descending, visualize, output);
            }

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

        private void BuildHeap(int[] array, int n, bool descending, bool visualize, TextBox output)
        {
            for (int i = (n - 2) / 2; i >= 0; i--)
            {
                SiftDown(array, i, n, descending, visualize, output);
            }
        }

        private void SiftDown(int[] array, int i, int heapSize, bool descending, bool visualize, TextBox output)
        {
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int target = i;

                if (left < heapSize)
                {
                    Comparisons++;
                    if (visualize && output != null)
                        output.Text += $"Сравниваем {array[i]} и {array[left]}\n";

                    if ((descending && array[left] < array[target]) ||
                        (!descending && array[left] > array[target]))
                        target = left;
                }

                if (right < heapSize)
                {
                    Comparisons++;
                    if (visualize && output != null)
                        output.Text += $"Сравниваем {array[target]} и {array[right]}\n";

                    if ((descending && array[right] < array[target]) ||
                        (!descending && array[right] > array[target]))
                        target = right;
                }

                if (target != i)
                {
                    if (visualize && output != null)
                    {
                        output.Text += $"Перестановка {array[i]} и {array[target]}\n";
                    }

                    Swap(array, i, target);
                    Permutations++;
                    i = target;
                }
                else
                    break;
            }
        }

        private void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }
}