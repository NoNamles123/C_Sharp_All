using System;
using C__Homework_1.Exceptions;
using System.Text;

namespace C__Homework_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Random rand = new Random();
            Console.WriteLine("Завдання 1, нажміть будь-яку клавішу для продовження");
            Console.ReadKey();
            int[] A = new int[5];
            double[,] B = new double[3, 4];
            double sum = 0;
            double product = 1;
            double neparneVColonki = 0;
            int parneA = 0;
            Console.WriteLine("Заповніть масив A:");
            for (int i = 0; i < A.Length; i++)
            {
                while (true)
                {
                    try
                    {
                        Console.Write($"A[{i}] = ");

                        if (!int.TryParse(Console.ReadLine(), out A[i]))
                        {
                            throw new InvalidNumberException("Введіть коректне ціле число!");
                        }

                        break;
                    }
                    catch (InvalidNumberException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Помилка: {ex.Message}");
                        Console.ResetColor();
                    }
                }
            }

            double max = A[0];
            double min = A[0];

            Console.WriteLine("Ваш масив A:");

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"{A[i]} ");

                if (A[i] > max)
                {
                    max = A[i];
                }

                if (A[i] < min)
                {
                    min = A[i];
                }

                sum += A[i];
                product *= A[i];

                if (A[i] % 2 == 0)
                {
                    parneA += A[i];
                }
            }

            Console.WriteLine("");
            Console.WriteLine($"Сума елементів масиву A: {sum}");
            Console.WriteLine("");
            Console.WriteLine("Заповнений масив B:");

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    B[i, j] = rand.NextDouble() * 10;

                    Console.Write($"{B[i, j]:F2} ");

                    max = Math.Max(max, B[i, j]);
                    min = Math.Min(min, B[i, j]);

                    product *= B[i, j];
                    sum += B[i, j];

                    if (j % 2 == 0)
                    {
                        neparneVColonki += B[i, j];
                    }
                }

                Console.WriteLine();
            }
            Console.WriteLine($"Максимальний елемент масивів: {max}");
            Console.WriteLine("");
            Console.WriteLine($"Мінімальний елемент масивів: {min}");
            Console.WriteLine("");
            Console.WriteLine($"Сума елементів масивів: {sum}");
            Console.WriteLine("");
            Console.WriteLine($"Добуток елементів масивів: {product}");
            Console.WriteLine("");
            Console.WriteLine($"Сума парних елементів масиву A: {parneA}");
            Console.WriteLine("");
            Console.WriteLine($"Сума непарних стовпців масиву B: {neparneVColonki}");
            Console.WriteLine("");
            Console.WriteLine("Завдання 2, нажміть будь-яку клавішу для продовження");
            Console.ReadKey();  
            Task2();
            Console.WriteLine("Завдання 3, нажміть будь-яку клавішу для продовження");
            Console.ReadKey();
            Task3();
        }
        static void Task2()
        {
            Random rand = new Random();
            int[,] A = new int[5, 5];
            int sum = 0;
            Console.WriteLine("Заповнений масив A:");
            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    A[i, j] = rand.Next(-100, 100);
                    Console.Write($"{A[i, j],5} ");
                }
                Console.WriteLine();
            }
            int min = A[0, 0];
            int max = A[0, 0];
            int minIndex = 0;
            int maxIndex = 0;

            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    if (A[i, j] < min)
                    {
                        min = A[i, j];
                        minIndex = i * A.GetLength(1) + j;
                    }
                    if (A[i, j] > max)
                    {
                        max = A[i, j];
                        maxIndex = i * A.GetLength(1) + j;
                    }
                }
            }

        }
        static void Task3()
        {
            Console.WriteLine("Честно не знаю як це зробити, вибачайте");
        }
    }
}