using System;

namespace SortingApp.Generators
{
    /// <summary>
    /// Клас, що відповідає за створення масивів із різними характеристиками розподілу даних.
    /// </summary>
    public class ArrayGenerator
    {
        private Random rand = new Random();

        /// <summary>
        /// Генерує масив цілих чисел заданого розміру в межах вказаного діапазону.
        /// </summary>
        /// <param name="n">Кількість елементів у масиві.</param>
        /// <param name="min">Мінімально можливе значення елемента.</param>
        /// <param name="max">Максимально можливе значення елемента.</param>
        /// <param name="type">Тип генерації: "Впорядкований", "Зворотно впорядкований" або будь-яке інше значення для випадкової генерації.</param>
        /// <returns>Згенерований масив цілих чисел.</returns>
        public int[] Generate(int n, int min, int max, string type)
        {
            int[] arr = new int[n];

            if (type == "Впорядкований")
            {
                for (int i = 0; i < n; i++) arr[i] = min + i * (max - min) / (n - 1);
            }
            else if (type == "Зворотно впорядкований")
            {
                for (int i = 0; i < n; i++) arr[i] = max - i * (max - min) / (n - 1);
            }
            else 
            {
                for (int i = 0; i < n; i++) arr[i] = rand.Next(min, max + 1);
            }
            return arr;
        }
    }
}