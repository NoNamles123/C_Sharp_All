using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_4._2.Tasks
{
    internal class Task1
    {
        public static void Run()
        {
            try
            {
                int[] array = new int[] { 1, 2, 3, 4, 5, 1, 2, 3 };
                Console.WriteLine($"Введіть з яким числом хочете порівняти:");
                int value = int.Parse(Console.ReadLine());
                BLL.Modules.Array arrayModule = new BLL.Modules.Array(array);
                Console.WriteLine($"Елементи більше {value}: {arrayModule.Greater(value)}");
                Console.WriteLine($"Елементи менше {value}: {arrayModule.Less(value)}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: введено не число.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    } 
}
