using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using BLL.Modules;

namespace HW_3._1.Tasks
{
    internal class Task3
    {
        public static void Run()
        {
            try 
            {
                Console.WriteLine("Введіть ваше ім'я:");
                string name = Console.ReadLine();
                Console.WriteLine();
                Console.WriteLine("Введіть ваше прізвище:");
                string surname = Console.ReadLine();
                Console.WriteLine();
                Console.WriteLine("Введіть ваше по батькові:");
                string patronymic = Console.ReadLine();
                Console.WriteLine();
                Console.WriteLine("Введіть серію вашого паспорта:");
                string pasportSerial = Console.ReadLine();
                Console.WriteLine();
                Console.WriteLine("Введіть дату видачі паспорта:");
                DateTime giveDate = DateTime.Parse(Console.ReadLine());
                Console.WriteLine();
                Console.WriteLine("Введіть дату закінчення дії паспорта:");
                DateTime expiryDate = DateTime.Parse(Console.ReadLine());
                Console.WriteLine();
                Passport passport = new Passport(pasportSerial, surname, name, patronymic, giveDate, expiryDate);
                Console.WriteLine($"Ім'я: {passport.name}");
                Console.WriteLine($"Прізвище: {passport.surname}");
                Console.WriteLine($"По батькові: {passport.patronymic}");
                Console.WriteLine($"Серія паспорта: {passport.pasportSerial}");
                Console.WriteLine($"Дата видачі паспорта: {passport.giveDate.ToShortDateString()}");
                Console.WriteLine($"Дата закінчення дії паспорта: {passport.expiryDate.ToShortDateString()}");
                Console.WriteLine();
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Завдання 3 виконано!");
                Console.WriteLine();
            }
        }
    }
}
