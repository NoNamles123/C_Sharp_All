using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Завдання 1");

            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("     being right is what gets you into real trouble.\r\n");
            Console.WriteLine("Bjarne Stroustrup");

            Console.WriteLine("Завдання 2");

            Console.Write("Enter number 1 -> ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number 2 -> ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number 3 -> ");
            int num3 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number 4 -> ");
            int num4 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number 5 -> ");
            int num5 = Convert.ToInt32(Console.ReadLine());
            int sum = num1 + num2 + num3 + num4 + num5;
            int product = num1 * num2 * num3 * num4 * num5;
            int max = num1;
            int min = num1;
            if (num2 > max) max = num2;
            if (num3 > max) max = num3;
            if (num4 > max) max = num4;
            if (num5 > max) max = num5;
            if (num2 < min) min = num2;
            if (num3 < min) min = num3;
            if (num4 < min) min = num4;
            if (num5 < min) min = num5;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Sum = {sum}");
            Console.WriteLine($"Max = {max}");
            Console.WriteLine($"Min = {min}");
            Console.WriteLine($"Product = {product}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Завдання 3");

            Console.Write("Enter six-digit number -> ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter six-digit number -> ");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number >= 100000 && number <= 999999)
            {
                int digit1 = number % 10;
                int digit2 = number / 10 % 10;
                int digit3 = number / 100 % 10;
                int digit4 = number / 1000 % 10;
                int digit5 = number / 10000 % 10;
                int digit6 = number / 100000;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Result = {digit1}{digit2}{digit3}{digit4}{digit5}{digit6}");
                Console.ForegroundColor = ConsoleColor.Blue;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Enter a six-digit number!");
                Console.ForegroundColor = ConsoleColor.Blue;
            }
        }
    }
}
