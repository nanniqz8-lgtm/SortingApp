using System.Diagnostics;
using SortingApp.Models;

namespace SortingApp.Algorithms
{
    /// <summary>
    /// Базовий абстрактний клас для всіх алгоритмів сортування.
    /// Надає загальну логіку для вимірювання часу виконання та підрахунку кількості порівнянь і перестановок.
    /// </summary>
    public abstract class SortingAlgorithm
    {
        /// <summary>
        /// Лічильник кількості виконаних порівнянь елементів.
        /// </summary>
        protected int comparisons = 0;
        /// <summary>
        /// Лічильник кількості виконаних перестановок (свопів) елементів.
        /// </summary>
        protected int swaps = 0;

        /// <summary>
        /// Головний метод, який ініціалізує лічильники, запускає таймер, 
        /// викликає реалізацію сортування та формує підсумковий звіт.
        /// </summary>
        /// <param name="array">Масив, який необхідно відсортувати.</param>
        /// <returns>Об'єкт <see cref="SortResult"/>, що містить відсортований масив та статистику виконання.</returns>
        public SortResult Sort(int[] array)
        {
            comparisons = 0;
            swaps = 0;
            var sw = Stopwatch.StartNew();

            SortImplementation(array);

            sw.Stop();
            return new SortResult(array, sw.ElapsedMilliseconds, comparisons, swaps, GetAlgorithmName());
        }

        /// <summary>
        /// Абстрактний метод, у якому безпосередньо реалізується логіка конкретного алгоритму сортування.
        /// </summary>
        /// <param name="array">Масив для сортування.</param>
        public abstract void SortImplementation(int[] array);
        /// <summary>
        /// Абстрактний метод, який має повертати назву конкретного алгоритму сортування.
        /// </summary>
        /// <returns>Рядок з назвою алгоритму.</returns>
        protected abstract string GetAlgorithmName();

        /// <summary>
        /// Допоміжний метод для обміну двох елементів масиву місцями.
        /// Автоматично збільшує лічильник перестановок.
        /// </summary>
        /// <param name="array">Масив, у якому відбувається перестановка.</param>
        /// <param name="i">Індекс першого елемента.</param>
        /// <param name="j">Індекс другого елемента.</param>
        protected void Swap(int[] array, int i, int j)
        {
            (array[i], array[j]) = (array[j], array[i]);
            swaps++;
        }
    }
}