using System;

namespace Lesson3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 7, 6, 5, 3, 4, 7, 6, 5, 8, 7, 6, 5 };
            Console.Write("Enter number 1 -> ");
            int search1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number 2 -> ");
            int search2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number 3 -> ");
            int search3 = Convert.ToInt32(Console.ReadLine());
            int count = 0;
            for (int i = 0; i < numbers.Length - 2; i++)
            {
                if (numbers[i] == search1 && numbers[i + 1] == search2 && numbers[i + 2] == search3)
                {
                    count++;
                }
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Count = {count}");
            Console.ForegroundColor = ConsoleColor.White;
            int[,] numbers2D =
           {
 { 5, 8, 2, 9 },
 { 3, 7, 1, 6 },
 { 4, 12, 10, 15 }
 };
            int max = numbers2D[0, 0];
            int min = numbers2D[0, 0];
            for (int i = 0; i < numbers2D.GetLength(0); i++)
            {
                for (int j = 0; j < numbers2D.GetLength(1); j++)
                {
                    if (numbers2D[i, j] > max)
                    {
                        max = numbers2D[i, j];
                    }

                    if (numbers2D[i, j] < min)
                    {
                        min = numbers2D[i, j];
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Max = {max}");
            Console.WriteLine($"Min = {min}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter sentence -> ");
            string sentence = Console.ReadLine();
            string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Words = {words.Length}");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}