using System;

namespace HW_4._2.Tasks
{
    internal class Task2
    {
        public static void Run()
        {
            try
            {
                int[] array = new int[] { 1, 2, 3, 4, 5, 1, 2, 3 };
                BLL.Modules.Array arrayModule = new BLL.Modules.Array(array);
                Console.WriteLine("Парні елементи:");
                arrayModule.ShowEven();

                Console.WriteLine("Непарні елементи:");
                arrayModule.ShowOdd();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}
