using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lesson_9._2.Math;

namespace Lesson_9._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Random random = new Random();
            #region Practuchna 9.1
            //Console.WriteLine("Завдання 1, натисніть любу клавішу щоб продовжити....");
            //Console.ReadKey();
            //Console.WriteLine("Введіть ваше число");
            //int number = int.Parse(Console.ReadLine());
            //Predicate<int> even = new Predicate<int>(Calc.IsEven);
            //Console.WriteLine();
            //Console.WriteLine("Парне?");
            //Console.WriteLine();
            //Console.WriteLine(even.Invoke(number));
            //Predicate<int> odd = new Predicate<int>(Calc.IsOdd);
            //Console.WriteLine();
            //Console.WriteLine("Непарне?");
            //Console.WriteLine();
            //Console.WriteLine(odd.Invoke(number));
            //Predicate<int> prime = new Predicate<int>(Calc.IsPrime);
            //Console.WriteLine();
            //Console.WriteLine("Просте?");
            //Console.WriteLine();
            //Console.WriteLine(prime.Invoke(number));
            //Predicate<int> Fibonachi = new Predicate<int>(Calc.IsInFibonachi);
            //Console.WriteLine();
            //Console.WriteLine("Це число находиться в фібоначі?");
            //Console.WriteLine();
            //Console.WriteLine(Fibonachi.Invoke(number));
            //Console.WriteLine("Завдання 2, натисніть любу клавішу щоб продовжити....");
            //Console.ReadKey();
            //Console.WriteLine("Введіть перше число");
            //int a = int.Parse(Console.ReadLine());
            //Console.WriteLine("Введіть друге число");
            //int b = int.Parse(Console.ReadLine());
            //Func<int, int, int> add = new Func<int, int, int>(Calc.Add);
            //Console.WriteLine();
            //Console.WriteLine("Додавання: ");
            //Console.WriteLine(add.Invoke(a, b));
            //Console.WriteLine();
            //Func<int, int, int> minus = new Func<int, int, int>(Calc.Minus);
            //Console.WriteLine();
            //Console.WriteLine("Віднімання: ");
            //Console.WriteLine(minus.Invoke(a, b));
            //Console.WriteLine();
            //Func<int, int, int> multiply = new Func<int, int, int>(Calc.Mult);
            //Console.WriteLine();
            //Console.WriteLine("Множення: ");
            //Console.WriteLine(multiply.Invoke(a, b));
            #endregion
            #region Practuchna 9.2
            Console.WriteLine("Завдання 1, натисніть любу клавішу щоб продовжити....");
            Console.ReadKey();
            Console.WriteLine();
            Console.WriteLine("Введіть ваше число");
            int number = int.Parse(Console.ReadLine());
            Func<int, string> check = delegate (int num)
            {
                if (num % 2 == 0)
                {
                    return "Парне";
                }
                else
                {
                    return "Непарне";
                }
            };

            Console.WriteLine();
            Console.WriteLine("Результат: ");
            Console.WriteLine(check.Invoke(number));
            Console.WriteLine();

            Console.WriteLine("Завдання 2, натисніть любу клавішу щоб продовжити....");
            Console.ReadKey();
            Console.WriteLine();
            Console.WriteLine("Введіть ваше число");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Введіть степінь");
            double b = double.Parse(Console.ReadLine());

            Func<double, double, double> power = delegate (double x, double y)
            {
                return System.Math.Pow(x, y);
            };

            Console.WriteLine();
            Console.WriteLine("Результат: ");
            Console.WriteLine(power.Invoke(a, b));
            Console.WriteLine();

            Console.WriteLine("Завдання 3, натисніть любу клавішу щоб продовжити....");
            Console.ReadKey();
            Console.WriteLine();
            Console.WriteLine("Введіть ваше число");
            double c = double.Parse(Console.ReadLine());
            Console.WriteLine("Введіть степінь");
            double d = double.Parse(Console.ReadLine());

            Func<double, double, double> powerLambda = (x, y) =>
            {
                return System.Math.Pow(x, y);
            };

            Console.WriteLine();
            Console.WriteLine("Результат: ");
            Console.WriteLine(powerLambda.Invoke(c, d));
            Console.WriteLine();

            Console.WriteLine("Завдання 4, натисніть любу клавішу щоб продовжити....");
            Console.ReadKey();
            Console.WriteLine();

            DateTime date = DateTime.Now;

            Func<DateTime, bool> weekend = (day) =>
            {
                if (day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            };

            Console.WriteLine("Сьогодні вихідний?");
            Console.WriteLine(weekend.Invoke(date));
            Console.WriteLine();

            Console.WriteLine("Завдання 5, натисніть любу клавішу щоб продовжити....");
            Console.ReadKey();
            Console.WriteLine();
            int[] numbers = new int[10];
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 100);
            }
            Console.WriteLine("Ваш масив:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
            Func<int[], (int, int)> maximal = (array) =>
            {
                int max = array[0];
                int index = 0;

                for (int i = 1; i < array.Length; i++)
                {
                    if (array[i] > max)
                    {
                        max = array[i];
                        index = i;
                    }
                }

                return (max, index);
            };
            (int, int) result = maximal.Invoke(numbers);
            Console.WriteLine("Максимальне число: ");
            Console.WriteLine(result.Item1);
            Console.WriteLine("Індекс числа: ");
            Console.WriteLine(result.Item2);

            Console.WriteLine("Завдання 6, натисніть любу клавішу щоб продовжити....");
            Console.ReadKey();
            Console.WriteLine();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 100);
            }
            Console.WriteLine("Ваш масив:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
            Func<int[], (int, int)> minumal = (array) =>
            {
                int min = array[0];
                int index = 0;

                for (int i = 1; i < array.Length; i++)
                {
                    if (array[i] < min)
                    {
                        min = array[i];
                        index = i;
                    }
                }

                return (min, index);
            };
            (int, int) resultMin = minumal.Invoke(numbers);
            Console.WriteLine("Мінімальне число: ");
            Console.WriteLine(resultMin.Item1);
            Console.WriteLine("Індекс числа: ");
            Console.WriteLine(resultMin.Item2);
            Console.WriteLine("Завдання 7, натисніть любу клавішу щоб продовжити....");
            Console.ReadKey();
            Console.WriteLine();

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 100);
            }

            Console.WriteLine("Ваш масив:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();

            Func<int[], int[]> oddNumbers = (array) =>
            {
                int count = 0;

                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] % 2 != 0)
                    {
                        count++;
                    }
                }

                int[] resultOdd = new int[count];
                int index = 0;

                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] % 2 != 0)
                    {
                        resultOdd[index] = array[i];
                        index++;
                    }
                }

                return resultOdd;
            };

            int[] resultOddNumbers = oddNumbers.Invoke(numbers);
            for (int i = 0; i < resultOddNumbers.Length; i++)
            {
                Console.Write(resultOddNumbers[i] + " ");
            }
            #endregion
        }
    }
}
