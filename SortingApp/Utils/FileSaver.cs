using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace SortingApp
{
    /// <summary>
    /// Надає методи для збереження результатів роботи програми у файл.
    /// </summary>
    public static class FileSaver
    {
        /// <summary>
        /// Зберігає текстовий звіт про сортування та елементи відсортованого масиву у вказаний файл.
        /// </summary>
        /// <param name="path">Шлях до файлу, у який буде виконано збереження.</param>
        /// <param name="array">Масив цілих чисел, який потрібно записати у файл.</param>
        /// <param name="report">Текстовий рядок зі звітом про результати сортування (час, порівняння, перестановки).</param>
        public static void Save(string path, int[] array, string report)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("=== РЕЗУЛЬТАТИ СОРТУВАННЯ ===\r\n");
                sw.WriteLine(report);
                sw.WriteLine("\r\nВідсортований масив:");
                for (int i = 0; i < array.Length; i++)
                    sw.WriteLine($"{i}: {array[i]}");
            }
        }
    }
}