using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SortingApp.Algorithms
{
    public class QuickSort : SortingAlgorithm
    {
        protected override string GetAlgorithmName() => "Quick Sort";

        /// <summary>
        /// Виконує сортування заданого масиву ітеративним методом швидкого сортування.
        /// </summary>
        /// <param name="array">Масив цілих чисел для сортування.</param>
        public override void SortImplementation(int[] array)
        {
            if (array == null || array.Length < 2) return;

            Stack<(int low, int high)> stack = new Stack<(int, int)>();
            stack.Push((0, array.Length - 1));

            while (stack.Count > 0)
            {
                var (low, high) = stack.Pop();

                if (low >= high) continue;

                int pi = Partition(array, low, high);

                if (pi + 1 < high)
                    stack.Push((pi + 1, high));

                if (low < pi - 1)
                    stack.Push((low, pi - 1));
            }
        }

        /// <summary>
        /// Виконує розбиття масиву (або його частини) навколо опорного елемента (півота).
        /// Опорним елементом обирається останній елемент діапазону.
        /// </summary>
        /// <param name="array">Масив, у якому виконується розбиття.</param>
        /// <param name="low">Початковий індекс діапазону розбиття.</param>
        /// <param name="high">Кінцевий індекс діапазону розбиття (також позиція початкового півота).</param>
        /// <returns>Кінцевий індекс опорного елемента після завершення переміщень.</returns>
        private int Partition(int[] array, int low, int high)
        {
            int pivot = array[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                comparisons++;
                if (array[j] < pivot)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, high);
            return i + 1;
        }
    }
}