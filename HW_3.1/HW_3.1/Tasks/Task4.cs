using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Modules;

namespace HW_3._1.Tasks
{
    internal class Task4
    {
        public static void Run()
        {
            try 
            {
                Console.WriteLine("Введіть ваш вираз");
                string input = Console.ReadLine();
                bool result = MyMath.Calculate(input);
                Console.WriteLine($"Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Завдання 4 виконано!");
                Console.WriteLine();
            }
        }
    }
}