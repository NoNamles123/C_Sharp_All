using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_2._1.Classes
{
    internal class Journal
    {
        private string journalName;
        private int journalYear;
        private string journalDescription;
        private string journalContactPhone;
        private string journalContactEmail;
        public void input()
        {
            Console.WriteLine("Введіть назву вашого журналу: ");
            journalName = Console.ReadLine();
            Console.WriteLine("Введіть рік випуску вашого журналу");
            journalYear = int.Parse(Console.ReadLine());
            Console.WriteLine("Введіть опис вашого журналу");
            journalDescription = Console.ReadLine();
            Console.WriteLine("Введіть контактний телефон вашого журналу");
            journalContactPhone = Console.ReadLine();
            Console.WriteLine("Введіть контактний email вашого журналу");
            journalContactEmail = Console.ReadLine();
        }
        public void Print()
        {
            Console.WriteLine("Ваш журнал:");
            Console.WriteLine();
            Console.WriteLine(journalName);
            Console.WriteLine();
            Console.WriteLine(journalYear);
            Console.WriteLine();
            Console.WriteLine(journalDescription);
            Console.WriteLine();
            Console.WriteLine(journalContactPhone);
            Console.WriteLine();
            Console.WriteLine(journalContactEmail);
            Console.WriteLine();
        }
        public void GetName()
        {
            Console.WriteLine("Назва вашого журналу: " + journalName);
        }
        public void GetYear()
        {
            Console.WriteLine("Рік випуску вашого журналу: " + journalYear);
        }
        public void GetDescription()
        {
            Console.WriteLine("Опис вашого журналу: " + journalDescription);
        }
        public void GetContactPhone()
        {
            Console.WriteLine("Контактний телефон вашого журналу: " + journalContactPhone);
        }
        public void GetContactEmail()
        {
            Console.WriteLine("Контактний email вашого журналу: " + journalContactEmail);
        }
        public void Cycle()
        {
            while (true)
            {
                Console.WriteLine("Введіть 1 щоб отримати назву журналу");
                Console.WriteLine("Введіть 2 щоб отримати рік випуску журналу");
                Console.WriteLine("Введіть 3 щоб отримати опис журналу");
                Console.WriteLine("Введіть 4 щоб отримати контактний телефон журналу");
                Console.WriteLine("Введіть 5 щоб отримати контактний email журналу");
                Console.WriteLine("Введіть 6 щоб вийти з програми");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        GetName();
                        Console.WriteLine();
                        break;
                    case "2":
                        GetYear();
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
