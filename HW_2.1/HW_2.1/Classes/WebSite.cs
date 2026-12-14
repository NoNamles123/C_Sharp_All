using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_2._1.Classes
{
    internal class WebSite
    {
        private string siteName;
        private string sitePath;
        private string siteDescription;
        private string siteIP;
        public void input()
        {
        Console.WriteLine("Введіть назву вашого сайту: ");
        siteName = Console.ReadLine();
        Console.WriteLine("Введіть шлях до вашого сайту");
        sitePath = Console.ReadLine();
        Console.WriteLine("Введіть опис вашого сайту");
        siteDescription = Console.ReadLine();
        Console.WriteLine("Введіть ІП вашого сайту");
        siteIP = Console.ReadLine();
        }
        public void Print()
        {
            Console.WriteLine("Ваш вебсайт:");
            Console.WriteLine();
            Console.WriteLine(siteName);
            Console.WriteLine();
            Console.WriteLine(sitePath);
            Console.WriteLine();
            Console.WriteLine(siteDescription);
            Console.WriteLine();
            Console.WriteLine(siteIP);
            Console.WriteLine();
        }
        public void GetName()
        {
            Console.WriteLine("Назва вашого сайту: " + siteName);
        }
        public void GetIP()
        {
            Console.WriteLine("ІП вашого сайту: " + siteIP);
        }
        public void GetDescription()
        {
            Console.WriteLine("Опис вашого сайту: " + siteDescription);
        }
        public void GetPath()
        {
            Console.WriteLine("Шлях до вашого сайту: " + sitePath);
        }
        public void Cycle()
        {
            while (true)
            {
                Console.WriteLine("Введіть 1 щоб отримати назву сайту");
                Console.WriteLine("Введіть 2 щоб отримати ІП сайту");
                Console.WriteLine("Введіть 3 щоб отримати опис сайту");
                Console.WriteLine("Введіть 4 щоб отримати шлях до сайту");
                Console.WriteLine("Введіть 5 щоб вийти з програми");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        GetName();
                        Console.WriteLine();
                        break;
                    case "2":
                        GetIP();
                        Console.WriteLine();
                        break;
                    case "3":
                        GetDescription();
                        Console.WriteLine();
                        break;
                    case "4":
                        GetPath();
                        Console.WriteLine();
                        break;
                    case "5":
                        Console.WriteLine();
                        return;
                    default:
                        Console.WriteLine("Невірний ввід, спробуйте ще раз.");
                        break;
                }
            }
        }
    }
}
