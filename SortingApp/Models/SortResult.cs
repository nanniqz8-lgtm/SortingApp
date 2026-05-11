using System;

namespace SortingApp.Models
{
    public class SortResult
    {
        public int[] SortedArray { get; }
        public long TimeMs { get; }
        public int Comparisons { get; }
        public int Swaps { get; }
        public string AlgorithmName { get; }

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="SortResult"/>.
        /// </summary>
        /// <param name="sorted">Відсортований масив.</param>
        /// <param name="time">Час виконання в мілісекундах.</param>
        /// <param name="comp">Кількість порівнянь.</param>
        /// <param name="swaps">Кількість перестановок.</param>
        /// <param name="name">Назва алгоритму.</param>
        public SortResult(int[] sorted, long time, int comp, int swaps, string name)
        {
            SortedArray = sorted;
            TimeMs = time;
            Comparisons = comp;
            Swaps = swaps;
            AlgorithmName = name;
        }

        public string GetFullReport()
        {
            return $"Алгоритм: {AlgorithmName}\r\n" +
                   $"Час виконання: {TimeMs} мс\r\n" +
                   $"Порівнянь: {Comparisons}\r\n" +
                   $"Перестановок: {Swaps}\r\n" +
                   $"Розмір масиву: {SortedArray.Length}\r\n";
        }
    }
}