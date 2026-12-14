using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Modules;

namespace HW_3._1.Tasks
{
    internal class Task1
    {
        public static void Run()
        {
            try
            {
                Console.WriteLine("2 - Двійкова");
                Console.WriteLine("8 - Вісімкова");
                Console.WriteLine("10 - Десяткова");
                Console.WriteLine("16 - Шістнадцяткова");
                Console.WriteLine();
                Console.WriteLine("Оберіть початкову систему числення:");
                Console.WriteLine();
                int inputSystem = int.Parse(Console.ReadLine());
                Console.WriteLine();
                Console.WriteLine("Оберіть кінцеву систему числення:");
                Console.WriteLine();
                int outputSystem = int.Parse(Console.ReadLine());
                Console.WriteLine();
                Console.WriteLine("Введіть число:");
                Console.WriteLine();
                string number = Console.ReadLine();
                Console.WriteLine();
                Console.WriteLine($"Результат: {MyMath.ConvertNumber(number, inputSystem, outputSystem)}");
                Console.WriteLine();
            }
            catch (OverflowException)
            {
                Console.WriteLine("Число виходить за межі int!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильний формат числа!");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Неправильна система числення або число!");
            }
            finally
            {
                Console.WriteLine("Завдання 1 виконано!");
                Console.WriteLine();
            }
        }
    }
}