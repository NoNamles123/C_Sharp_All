using System;
using BLL.Modules;
using BLL.Logic;
using HW_3._2.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Завдання 1(2), нажміть любу клавішу щоб продовжити: ");
            Console.ReadKey();
            Task1.Run();
        }
    }
}
