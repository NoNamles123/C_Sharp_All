using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_1._1.Tasks
{
    internal class Task2
    {
        public static void Run()
        {
            Console.Write("Введіть вираз: ");
            string expression = Console.ReadLine();
            expression += "+";
            string number = "";
            int result = 0;
            char operation = '+';

            for (int i = 0; i < expression.Length; i++)
            {
                if (expression[i] == '+' || expression[i] == '-')
                {
                    if (number != "")
                    {
                        if (operation == '+')
                        {
                            result += Convert.ToInt32(number);
                        }
                        else
                        {
                            result -= Convert.ToInt32(number);
                        }
                    }
                    operation = expression[i];
                    number = "";
                }
                else if (expression[i] != ' ')
                {
                    number += expression[i];
                }
            }
            Console.WriteLine($"Результат = {result}");
        }
    }
}