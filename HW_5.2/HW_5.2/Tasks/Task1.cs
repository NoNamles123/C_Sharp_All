using System;
using BLL.Logic;
using BLL.Modules;

namespace HW_5._2.Tasks
{
    internal class Task1
    {
        public static void Run()
        {
            EmployeeManager manager = new EmployeeManager();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("1. Додати користувача");
                Console.WriteLine("2. Видалити користувача");
                Console.WriteLine("3. Змінити логін та пароль");
                Console.WriteLine("4. Отримати пароль за логіном");
                Console.WriteLine("5. Додати співробітника");
                Console.WriteLine("6. Видалити співробітника");
                Console.WriteLine("0. Вихід");
                Console.WriteLine();
                Console.Write("Виберіть дію: ");
                try
                {
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Console.Write("Логін: ");
                            string login = Console.ReadLine();

                            Console.Write("Пароль: ");
                            string password = Console.ReadLine();

                            manager.AddUser(login, password);
                            Console.WriteLine("Користувача додано!");
                            break;

                        case 2:
                            Console.Write("Логін: ");
                            manager.RemoveUser(Console.ReadLine());

                            Console.WriteLine("Користувача видалено!");
                            break;

                        case 3:
                            Console.Write("Старий логін: ");
                            string oldLogin = Console.ReadLine();
                            Console.Write("Новий логін: ");
                            string newLogin = Console.ReadLine();
                            Console.Write("Новий пароль: ");
                            string newPassword = Console.ReadLine();
                            manager.ChangeUser(oldLogin, newLogin, newPassword);
                            Console.WriteLine("Інформацію змінено!");
                            break;
                        case 4:
                            Console.Write("Логін: ");
                            string searchLogin = Console.ReadLine();
                            Console.WriteLine($"Пароль: {manager.GetPassword(searchLogin)}");
                            break;
                        case 5:
                            Console.Write("Ім'я: ");
                            string name = Console.ReadLine();
                            Console.Write("Прізвище: ");
                            string surname = Console.ReadLine();
                            Console.Write("Дата народження: ");
                            DateTime birthDate = DateTime.Parse(Console.ReadLine());
                            Console.Write("Зарплата: ");
                            decimal salary = decimal.Parse(Console.ReadLine());
                            Console.Write("Посада: ");
                            string position = Console.ReadLine();
                            Console.Write("Дата прийняття на роботу: ");
                            DateTime hireDate = DateTime.Parse(Console.ReadLine());
                            Employee employee = new Employee(
                                name, surname, birthDate,
                                salary, position, hireDate);

                            int id = manager.AddEmployee(employee);
                            Console.WriteLine($"Співробітника додано! ID: {id}");
                            break;
                        case 6:
                            Console.Write("ID співробітника: ");
                            int employeeId = int.Parse(Console.ReadLine());
                            manager.RemoveEmployee(employeeId);
                            Console.WriteLine("Співробітника видалено!");
                            break;
                        case 0:
                            return;
                        default:
                            Console.WriteLine("Невідома команда!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.WriteLine();
                Console.WriteLine("Нажміть любу клавішу щоб продовжити:");
                Console.ReadKey();
            }
        }
    }
}