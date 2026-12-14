using System;
using System.Text;
using HW_4._2.Tasks;

namespace HW_4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Завдання 1, нажміть любу клавішу щоб продовжити:");
            Console.ReadKey();
            Task1.Run();
            Console.WriteLine("Завдання 2, нажміть любу клавішу щоб продовжити:");
            Console.ReadKey();
            Task2.Run();
            Console.WriteLine("Завдання 3, нажміть любу клавішу щоб продовжити:");
            Console.ReadKey();
            Task3.Run();
        }
    }
}
