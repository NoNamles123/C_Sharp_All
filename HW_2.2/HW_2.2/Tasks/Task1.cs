using System;
using BLL.Modules;

namespace HW.Tasks
{
    internal class Task1
    {
        public static void Run()
        {
            try
            {
                Console.Write("Введіть початкову суму: ");
                Money money = new Money(decimal.Parse(Console.ReadLine()));

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine($"Поточна сума: {money}");
                    Console.WriteLine();
                    Console.WriteLine("1. Додавання (+)");
                    Console.WriteLine("2. Віднімання (-)");
                    Console.WriteLine("3. Ділення (/)");
                    Console.WriteLine("4. Множення (*)");
                    Console.WriteLine("5. Додати копійку (++)");
                    Console.WriteLine("6. Відняти копійку (--)");
                    Console.WriteLine("7. Менше (<)");
                    Console.WriteLine("8. Більше (>)");
                    Console.WriteLine("9. Дорівнює (==)");
                    Console.WriteLine("10. Не дорівнює (!=)");
                    Console.WriteLine("0. Вихід");
                    Console.WriteLine();
                    Console.Write("Виберіть операцію: ");
                    int choice = int.Parse(Console.ReadLine());
                    try
                    {
                        switch (choice)
                        {
                            case 1:
                                Console.Write("Введіть суму: ");
                                money = money + decimal.Parse(Console.ReadLine());
                                break;

                            case 2:
                                Console.Write("Введіть суму: ");
                                money = money - new Money(decimal.Parse(Console.ReadLine()));
                                break;

                            case 3:
                                Console.Write("Введіть дільник: ");
                                money = money / int.Parse(Console.ReadLine());
                                break;

                            case 4:
                                Console.Write("Введіть множник: ");
                                money = money * int.Parse(Console.ReadLine());
                                break;

                            case 5:
                                money++;
                                break;

                            case 6:
                                money--;
                                break;

                            case 7:
                                Console.Write("Введіть суму: ");
                                Console.WriteLine(money < new Money(decimal.Parse(Console.ReadLine())));
                                break;

                            case 8:
                                Console.Write("Введіть суму: ");
                                Console.WriteLine(money > new Money(decimal.Parse(Console.ReadLine())));
                                break;

                            case 9:
                                Console.Write("Введіть суму: ");
                                Console.WriteLine(money == new Money(decimal.Parse(Console.ReadLine())));
                                break;

                            case 10:
                                Console.Write("Введіть суму: ");
                                Console.WriteLine(money != new Money(decimal.Parse(Console.ReadLine())));
                                break;

                            case 0:
                                return;

                            default:
                                Console.WriteLine("Невідома операція!");
                                break;
                        }

                        Console.WriteLine($"Поточна сума: {money}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Помилка: {ex.Message}");
                    }

                    Console.WriteLine("Нажміть любу клавішу щоб продовжити:");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}