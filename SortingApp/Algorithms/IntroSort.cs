using SortingApp.Algorithms;
using System;

/// <summary>
/// Реалізація алгоритму інтроспективного сортування (Intro Sort), 
/// який поєднує швидке сортування (Quick Sort), пірамідальне сортування (Heap Sort) 
/// та сортування включенням (Insertion Sort) для досягнення оптимальної продуктивності.
/// </summary>
public class IntroSort : SortingAlgorithm
{
    protected override string GetAlgorithmName() => "Intro Sort";

    /// <summary>
    /// Основний метод, що запускає процес інтроспективного сортування.
    /// Визначає максимально дозволену глибину рекурсії.
    /// </summary>
    /// <param name="array">Масив, який потрібно відсортувати.</param>
    public override void SortImplementation(int[] array)
    {
        if (array.Length <= 1) return;

        int maxDepth = 2 * (int)Math.Log(array.Length, 2);
        IntroSortRecursive(array, 0, array.Length - 1, maxDepth);
    }
    /// <summary>
    /// Рекурсивна функція, яка керує вибором алгоритму сортування залежно від розміру підмасиву та глибини рекурсії.
    /// </summary>
    /// <param name="array">Масив для сортування.</param>
    /// <param name="low">Початковий індекс поточного підмасиву.</param>
    /// <param name="high">Кінцевий індекс поточного підмасиву.</param>
    /// <param name="depthLimit">Залишок глибини рекурсії до перемикання на Heap Sort.</param>

    private void IntroSortRecursive(int[] array, int low, int high, int depthLimit)
    {
        int n = high - low + 1;

        if (n < 16)
        {
            InsertionSort(array, low, high);
            return;
        }

        if (depthLimit == 0)
        {
            
            HeapSort heap = new HeapSort();
            
            int[] subArray = new int[n];
            Array.Copy(array, low, subArray, 0, n);
            heap.SortImplementation(subArray);
            Array.Copy(subArray, 0, array, low, n);
            return;
        }

        int pivotIndex = Partition(array, low, high);
        IntroSortRecursive(array, low, pivotIndex - 1, depthLimit - 1);
        IntroSortRecursive(array, pivotIndex + 1, high, depthLimit - 1);
    }

    /// <summary>
    /// Виконує розбиття масиву навколо опорного елемента (півота).
    /// </summary>
    /// <param name="array">Масив.</param>
    /// <param name="low">Початковий індекс для розбиття.</param>
    /// <param name="high">Кінцевий індекс для розбиття.</param>
    /// <returns>Індекс, на якому опинився опорний елемент після розбиття.</returns>
    private int Partition(int[] array, int low, int high)
    {
        MedianOfThree(array, low, (low + high) / 2, high);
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

    /// <summary>
    /// Знаходить медіану серед трьох елементів (першого, середнього та останнього) 
    /// і розміщує її на позицію <paramref name="c"/> (в кінець) для використання як півота.
    /// </summary>
    /// <param name="array">Масив.</param>
    /// <param name="a">Індекс першого елемента.</param>
    /// <param name="b">Індекс середнього елемента.</param>
    /// <param name="c">Індекс останнього елемента.</param>
    private void MedianOfThree(int[] array, int a, int b, int c)
    {
        if (array[a] > array[b]) Swap(array, a, b);
        if (array[a] > array[c]) Swap(array, a, c);
        if (array[b] > array[c]) Swap(array, b, c);
        Swap(array, b, c);
    }

    /// <summary>
    /// Виконує сортування включенням (Insertion Sort) для невеликих підмасивів.
    /// </summary>
    /// <param name="array">Масив.</param>
    /// <param name="low">Початковий індекс підмасиву.</param>
    /// <param name="high">Кінцевий індекс підмасиву.</param>
    private void InsertionSort(int[] array, int low, int high)
    {
        for (int i = low + 1; i <= high; i++)
        {
            int key = array[i];
            int j = i - 1;
            while (j >= low && array[j] > key)
            {
                comparisons++;
                array[j + 1] = array[j];
                j--;
                swaps++;
            }
            array[j + 1] = key;
        }
    }
}