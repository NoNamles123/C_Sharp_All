using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Modules;

namespace HW_3._1.Tasks
{
    internal class Task2
    {
        public static void Run()
        {
            try
            {
                Console.WriteLine("Введіть число від 1 до 9 словами англійською:");
                Console.WriteLine();

                string input = Console.ReadLine();

                Console.WriteLine();
                Console.WriteLine($"Результат: {IntToString.StringToInt(input)}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Завдання 2 виконано!");
                Console.WriteLine();
            }
        }
    }
}