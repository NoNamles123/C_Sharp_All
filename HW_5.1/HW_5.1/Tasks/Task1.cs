using System;

namespace HW_5._1.Tasks
{
    internal class Task1
    {
        public static void Run()
        {
            try
            {
                int[] array = { 1, 2, 3, 4, 5 };

                BLL.Modules.Array arrayModule = new BLL.Modules.Array(array, Console.WriteLine);

                arrayModule.Show();

                Console.WriteLine();

                arrayModule.Show("Елементи масиву:");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}