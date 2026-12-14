using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_2._1.Classes
{
    internal class Shop
    {
        private string shopName;
        private string shopAddress;
        private string shopDescription;
        private string shopContactPhone;
        private string shopContactEmail;
        public void input()
        {
            Console.WriteLine("Введіть назву вашого магазину: ");
            shopName = Console.ReadLine();
            Console.WriteLine("Введіть адресу вашого магазину");
            shopAddress = Console.ReadLine();
            Console.WriteLine("Введіть опис профілю вашого магазину");
            shopDescription = Console.ReadLine();
            Console.WriteLine("Введіть контактний телефон вашого магазину");
            shopContactPhone = Console.ReadLine();
            Console.WriteLine("Введіть контактний email вашого магазину");
            shopContactEmail = Console.ReadLine();
        }
        public void Print()
        {
            Console.WriteLine("Ваш магазин:");
            Console.WriteLine();
            Console.WriteLine(shopName);
            Console.WriteLine();
            Console.WriteLine(shopAddress);
            Console.WriteLine();
            Console.WriteLine(shopDescription);
            Console.WriteLine();
            Console.WriteLine(shopContactPhone);
            Console.WriteLine();
            Console.WriteLine(shopContactEmail);
            Console.WriteLine();
        }

        public void GetName()
        {
            Console.WriteLine("Назва вашого магазину: " + shopName);
        }
        public void GetAddress()
        {
            Console.WriteLine("Адреса вашого магазину: " + shopAddress);
        }
        public void GetDescription()
        {
            Console.WriteLine("Опис профілю вашого магазину: " + shopDescription);
        }
        public void GetContactPhone()
        {
            Console.WriteLine("Контактний телефон вашого магазину: " + shopContactPhone);
        }
        public void GetContactEmail()
        {
            Console.WriteLine("Контактний email вашого магазину: " + shopContactEmail);
        }
        public void Cycle()
        {
            while (true)
            {
                Console.WriteLine("Введіть 1 щоб отримати назву магазину");
                Console.WriteLine("Введіть 2 щоб отримати адресу магазину");
                Console.WriteLine("Введіть 3 щоб отримати опис магазину");
                Console.WriteLine("Введіть 4 щоб отримати контактний телефон магазину");
                Console.WriteLine("Введіть 5 щоб отримати контактний email магазину");
                Console.WriteLine("Введіть 6 щоб вийти з програми");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        GetName();
                        Console.WriteLine();
                        break;
                    case "2":
                        GetAddress  ();
                        Console.WriteLine();
                        break;
                    case "3":
                        GetDescription();
                        Console.WriteLine();
                        break;
                    case "4":
                        GetContactPhone();
                        Console.WriteLine();
                        break;
                    case "5":
                        GetContactEmail();
                        Console.WriteLine();
                        break;
                    case "6":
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
