using System;
using HW_5._1.Tasks;
using System.Text;

namespace HW_5._1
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
