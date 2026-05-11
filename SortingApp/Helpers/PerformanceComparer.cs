using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SortingApp.Algorithms;

namespace SortingApp.Helpers
{
    /// <summary>
    /// Клас для порівняння продуктивності різних алгоритмів сортування.
    /// </summary>
    public class PerformanceComparer
    {
        /// <summary>
        /// Почергово застосовує всі доступні алгоритми сортування до копій заданого масиву 
        /// та формує порівняльний текстовий звіт.
        /// </summary>
        /// <param name="original">Оригінальний масив цілих чисел, на якому проводиться тестування.</param>
        /// <returns>Рядок, що містить звіт про час виконання (в мілісекундах), кількість порівнянь та перестановок для кожного алгоритму.</returns>
        public string CompareAll(int[] original)
        {
            StringBuilder sb = new StringBuilder("=== ПОРІВНЯННЯ ВСІХ АЛГОРИТМІВ ===\r\n\r\n");
            var algos = new SortingAlgorithm[] { new QuickSort(), new HeapSort(), new SmoothSort(), new IntroSort() };
            var names = new[] { "Quick Sort", "Heap Sort", "Smooth Sort", "Intro Sort" };

            for (int i = 0; i < algos.Length; i++)
            {
                var res = algos[i].Sort((int[])original.Clone());
                sb.AppendLine($"{names[i]}: {res.TimeMs} мс | порівнянь: {res.Comparisons} | перестановок: {res.Swaps}");
            }
            return sb.ToString();
        }
    }
}
