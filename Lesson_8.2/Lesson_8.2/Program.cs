using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8._2
{
    public delegate bool ParneOrNeparne(int number);

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Завдання 1, натисніть любу кнопку щоб продовжити...");
            Console.ReadKey();
            Calc.CalcLogic calcLogic = new Calc.CalcLogic();
            calcLogic.Run();
            Console.WriteLine("Завдання 2, натисніть любу кнопку щоб продовжити...");
            Console.ReadKey();
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            List<int> even = FilterNumbers(numbers, Calc.Calc.IsEven);
            List<int> odd = FilterNumbers(numbers, Calc.Calc.IsOdd);
            List<int> prime = FilterNumbers(numbers, Calc.Calc.IsPrime);
            Console.WriteLine("Парні: " + string.Join(", ", even));
            Console.WriteLine("Непарні: " + string.Join(", ", odd));
            Console.WriteLine("Прості: " + string.Join(", ", prime));
            Console.WriteLine("Натисніть для продовження любу клавішу");
            Console.ReadKey();
        }
        static List<int> FilterNumbers(List<int> numbers, ParneOrNeparne check)
        {
            List<int> result = new List<int>();

            foreach (int number in numbers)
            {
                if (check.Invoke(number))
                {
                    result.Add(number);
                }
            }

            return result;

        }
    }
}
