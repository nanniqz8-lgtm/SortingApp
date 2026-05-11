using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortingApp.Algorithms
{
    public class HeapSort : SortingAlgorithm
    {
        protected override string GetAlgorithmName() => "Heap Sort";

        /// <summary>
        /// Виконує пірамідальне сортування заданого масиву.
        /// Спочатку будується купа (max-heap), після чого максимальні елементи 
        /// послідовно переміщуються в кінець масиву.
        /// </summary>
        /// <param name="array">Масив цілих чисел для сортування.</param>
        public override void SortImplementation(int[] array)
        {
            int n = array.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(array, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                Swap(array, 0, i);
                Heapify(array, i, 0);
            }
        }

        /// <summary>
        /// Відновлює властивість купи (max-heap) для піддерева з коренем у заданому вузлі.
        /// </summary>
        /// <param name="array">Масив, що представляє купу.</param>
        /// <param name="n">Поточний робочий розмір купи (кількість невідсортованих елементів).</param>
        /// <param name="i">Індекс кореневого вузла поточного піддерева.</param>
        private void Heapify(int[] array, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n)
            {
                comparisons++;
                if (array[left] > array[largest]) largest = left;
            }
            if (right < n)
            {
                comparisons++;
                if (array[right] > array[largest]) largest = right;
            }

            if (largest != i)
            {
                Swap(array, i, largest);
                Heapify(array, n, largest);
            }
        }
    }
}