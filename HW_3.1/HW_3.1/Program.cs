using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Modules;
using HW_3._1.Tasks;

namespace HW_3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("завдання 1, нажміть будь-яку клавішу для продовження: ");
            Console.ReadKey();
            Task1.Run();
            Console.WriteLine("завдання 2, нажміть будь-яку клавішу для продовження: ");
            Console.ReadKey();
            Task2.Run();
            Console.WriteLine("завдання 3, нажміть будь-яку клавішу для продовження: ");
            Console.ReadKey();
            Task3.Run();
            Console.WriteLine("завдання 4, нажміть будь-яку клавішу для продовження: ");
            Console.ReadKey();
            Task4.Run();
        }
    }
}
