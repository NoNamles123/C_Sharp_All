using System;

namespace HW_5._1.Tasks
{
    internal class Task3
    {
        public static void Run()
        {
            try
            {
                int[] array = { 5, 2, 8, 1, 4 };

                BLL.Modules.Array arrayModule =
                    new BLL.Modules.Array(array, Console.WriteLine);

                arrayModule.Show("Початковий масив:");

                arrayModule.SortAsc();
                arrayModule.Show("Сортування за зростанням:");

                arrayModule.SortDesc();
                arrayModule.Show("Сортування за спаданням:");

                arrayModule.SortByParam(true);
                arrayModule.Show("Сортування з параметром true:");

                arrayModule.SortByParam(false);
                arrayModule.Show("Сортування з параметром false:");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}