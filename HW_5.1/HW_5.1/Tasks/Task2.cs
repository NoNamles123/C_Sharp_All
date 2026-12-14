using System;

namespace HW_5._1.Tasks
{
    internal class Task2
    {
        public static void Run()
        {
            try
            {
                int[] array = { 5, 2, 8, 1, 4 };
                BLL.Modules.Array arrayModule = new BLL.Modules.Array(array, Console.WriteLine);
                Console.WriteLine($"Максимум: {arrayModule.Max()}");
                Console.WriteLine($"Мінімум: {arrayModule.Min()}");
                Console.WriteLine($"Середнє: {arrayModule.Avg()}");
                Console.Write("Введіть число для пошуку: ");
                int value = int.Parse(Console.ReadLine());
                Console.WriteLine($"Число знайдено: {arrayModule.Search(value)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}