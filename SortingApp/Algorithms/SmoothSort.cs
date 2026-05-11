using System;

namespace SortingApp.Algorithms
{
    public class SmoothSort : SortingAlgorithm
    {
        protected override string GetAlgorithmName() => "Smooth Sort";

        /// <summary>
        /// Послідовність чисел Леонардо: L(0)=1, L(1)=1, L(k) = L(k-1) + L(k-2) + 1.
        /// Використовується для визначення розмірів куп у алгоритмі.
        /// </summary>
        private static readonly int[] LP = {
            1, 1, 3, 5, 9, 15, 25, 41, 67, 109, 177, 287, 465, 753, 1219, 1973,
            3193, 5167, 8361, 13529, 21891, 35421, 57313, 92735, 150049, 242785,
            392835, 635621, 1028457, 1664079, 2692537, 4356617, 7049155, 11405773,
            18454929, 29860703, 48315633, 78176337, 126491971, 204668309, 331160281,
            535828591, 866988873
        };

        /// <summary>
        /// Виконує основний процес плавного сортування масиву.
        /// Процес складається з двох фаз: побудови куп Леонардо (прямий прохід) 
        /// та витягування елементів (зворотний прохід).
        /// </summary>
        /// <param name="a">Масив цілих чисел, який потрібно відсортувати.</param>
        public override void SortImplementation(int[] a)
        {
            int n = a.Length;
            if (n <= 1) return;

            int[] trees = new int[64];
            int numTrees = 0;

            for (int q = 0; q < n; q++)
            {
                
                if (numTrees >= 2 && trees[numTrees - 2] == trees[numTrees - 1] + 1)
                {
                    trees[numTrees - 2]++;
                    numTrees--;
                }
                else
                {
                    if (numTrees >= 1 && trees[numTrees - 1] == 1)
                    {
                        trees[numTrees] = 0;
                    }
                    else
                    {
                        trees[numTrees] = 1;
                    }
                    numTrees++;
                }

                Trinkle(a, q, numTrees, trees);
            }

            for (int q = n - 1; q > 0; q--)
            {
                if (trees[numTrees - 1] < 2)
                {
                    numTrees--;
                }
                else
                {
                    int order = trees[numTrees - 1];
                    numTrees--;

                    int rightRoot = q - 1;
                    int leftRoot = q - 1 - LP[order - 2];

                    trees[numTrees] = order - 1;
                    numTrees++;
                    Trinkle(a, leftRoot, numTrees, trees);

                    trees[numTrees] = order - 2;
                    numTrees++;
                    Trinkle(a, rightRoot, numTrees, trees);
                }
            }
        }

        /// <summary>
        /// Виконує просіювання елемента всередині однієї купи Леонардо.
        /// </summary>
        /// <param name="a">Масив, що сортується.</param>
        /// <param name="root">Індекс кореня поточної купи.</param>
        /// <param name="order">Порядок поточної купи Леонардо.</param>
        private void Sift(int[] a, int root, int order)
        {
            while (order >= 2)
            {
                int right = root - 1;
                int left = root - 1 - LP[order - 2];
                int maxChild = right;
                int maxChildOrder = order - 2;

                comparisons++;
                if (a[left] > a[right])
                {
                    maxChild = left;
                    maxChildOrder = order - 1;
                }

                comparisons++;
                if (a[root] >= a[maxChild])
                {
                    break;
                }

                Swap(a, root, maxChild);
                root = maxChild;
                order = maxChildOrder;
            }
        }

        /// <summary>
        /// Відновлює властивість піраміди вздовж коренів різних куп у рядку.
        /// </summary>
        /// <param name="a">Масив, що сортується.</param>
        /// <param name="root">Індекс поточного кореня дерева.</param>
        /// <param name="numTrees">Загальна кількість дерев (куп) у рядку.</param>
        /// <param name="trees">Масив, який зберігає порядки існуючих куп Леонардо.</param>
        private void Trinkle(int[] a, int root, int numTrees, int[] trees)
        {
            int currentTree = numTrees - 1;
            int currentRoot = root;

            while (currentTree > 0)
            {
                int order = trees[currentTree];
                int prevRoot = currentRoot - LP[order];

                comparisons++;
                if (a[prevRoot] <= a[currentRoot])
                {
                    break;
                }

                if (order >= 2)
                {
                    int right = currentRoot - 1;
                    int left = currentRoot - 1 - LP[order - 2];

                    comparisons++;
                    if (a[prevRoot] <= a[left])
                    {
                        break;
                    }

                    comparisons++;
                    if (a[prevRoot] <= a[right])
                    {
                        break;
                    }
                }

                Swap(a, currentRoot, prevRoot);
                currentRoot = prevRoot;
                currentTree--;
            }

            Sift(a, currentRoot, trees[currentTree]);
        }
    }
}