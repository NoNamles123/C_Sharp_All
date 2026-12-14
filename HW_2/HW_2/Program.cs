using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C__Homework_1.Exceptions;
using HW_2.Tasks;

namespace HW_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Завдання 1, Нажміть на будь-яку клавішу для продовження...");
            Console.ReadKey();
            Task_1.RunTask1();
            Console.WriteLine();
            Console.WriteLine("Завдання 1, Нажміть на будь-яку клавішу для продовження...");
            Console.ReadKey();
            Task_2.RunTask2();
            Task_3.RunTask3();
            Task_4.RunTask4();
        }
        
    }
}
