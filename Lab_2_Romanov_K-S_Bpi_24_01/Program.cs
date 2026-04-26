using System;
using System.Collections.Generic;

namespace Lab_2_Romanov_K_S_Bpi_24_01
{
    internal class Program
    {
        static int Factorial(int n)
        {

            if (n <= 1)
                return 1;

            return n * Factorial(n - 1);
        }

        static List<List<int>> GetArrangements(int[] elements, int m)
        {
            List<List<int>> result = new List<List<int>>();
            int[] current = new int[m];
            bool[] used = new bool[elements.Length];
            GenerateArrangements(elements, m, 0, current, used, result);
            return result;
        }

        static void GenerateArrangements(int[] elements, int m, int depth, int[] current, bool[] used, List<List<int>> result)
        {
            if (depth == m)
            {
                List<int> arrangement = new List<int>();
                for (int i = 0; i < m; i++)
                {
                    arrangement.Add(current[i]);
                }
                result.Add(arrangement);
                return;
            }

            for (int i = 0; i < elements.Length; i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    current[depth] = elements[i];
                    GenerateArrangements(elements, m, depth + 1, current, used, result);
                    used[i] = false;
                }
            }
        }

        static void Main()
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int n = numbers.Length;
            int m = 3;

            // A(n(elements), m) = n! / (n-m)!     
            int arrangementsCount = Factorial(n) / Factorial(n - m);

            List<List<int>> arrangements = GetArrangements(numbers, m);

            Console.WriteLine("Все размещения:");
            for (int i = 0; i < arrangements.Count; i++)
            {
                Console.Write((i + 1) + ": (");
                for (int j = 0; j < arrangements[i].Count; j++)
                {
                    Console.Write(arrangements[i][j]);
                    if (j < arrangements[i].Count - 1)
                        Console.Write(", ");
                }
                Console.WriteLine(")");
            }

            Console.WriteLine("Массив чисел: 1, 2, 3, 4, 5, 6, 7, 8, 9, 10");
            Console.WriteLine("Размещение по " + m + " элемента");
            Console.WriteLine("Количество размещений: A(10,3) = 10! / 7! = " + arrangementsCount);
            Console.WriteLine();

            Console.WriteLine("Всего получено размещений: " + arrangements.Count);
        }
    }
}