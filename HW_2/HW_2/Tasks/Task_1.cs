using C__Homework_1.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_2.Tasks
{
    internal class Task_1
    {
        public static void RunTask1()
        {
            int[,] A = new int[2, 2];
            int[,] B = new int[2, 2];
            Console.WriteLine("Введіть елементи матриці А:");
            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    while (true)
                    {
                        try
                        {
                            Console.Write($"A[{i},{j}] = ");

                            if (!int.TryParse(Console.ReadLine(), out A[i, j]))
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
            }
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    while (true)
                    {
                        try
                        {
                            Console.Write($"B[{i},{j}] = ");

                            if (!int.TryParse(Console.ReadLine(), out B[i, j]))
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
            }
            Console.WriteLine("Введіть число на яке помножити матриці:");

        }

    }
}
