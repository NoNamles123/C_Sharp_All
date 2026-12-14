using System;


namespace HW_4._2.Tasks
{
    internal class Task3
    {
        public static void Run()
        {
            try
            {
                int[] array = new int[] { 1, 2, 3, 4, 5, 1, 2, 3 };
                BLL.Modules.Array arrayModule = new BLL.Modules.Array(array);
                Console.WriteLine($"Кількість різних елементів: {arrayModule.CountDistinct()}");
                Console.WriteLine($"Введіть число для порівняння:");
                int value = int.Parse(Console.ReadLine());
                Console.WriteLine($"Кількість елементів, рівних {value}: {arrayModule.EqualToValue(value)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}
