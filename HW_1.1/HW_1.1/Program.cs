using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW_1._1.Tasks;
namespace HW_1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("завдання 1, нажміть любу клавішу щоб продовжити");
            Console.ReadKey();
            Task1.Run();
            Console.WriteLine("завдання 2, нажміть любу клавішу щоб продовжити");
            Console.ReadKey();
            Task2.Run();
            Console.WriteLine("завдання 3, нажміть любу клавішу щоб продовжити");
            Console.ReadKey();
            Task3.Run();
            Console.WriteLine("завдання 4, нажміть любу клавішу щоб продовжити");
            Console.ReadKey();
            Task4.Run();
        }
    }
}
