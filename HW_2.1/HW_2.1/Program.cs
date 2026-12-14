using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using HW_2._1.Classes;

namespace HW_2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Завдання 1(4) нажміть любу кнопку щоб продовжити..");
            Console.ReadKey();
            WebSite webSite = new WebSite();
            webSite.input();
            webSite.Print();
            webSite.Cycle();
            Console.WriteLine("Завдання 2(5) нажміть любу кнопку щоб продовжити..");
            Console.ReadKey();
            Journal journal = new Journal();
            journal.input();
            journal.Print();
            journal.Cycle();
            Console.WriteLine("Завдання 3(6) нажміть любу кнопку щоб продовжити..");
            Console.ReadKey();
            Shop shop = new Shop();
            shop.input();
            shop.Print();
            shop.Cycle();
        }
    }
}
