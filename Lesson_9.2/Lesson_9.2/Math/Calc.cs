using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9._2.Math
{
    internal class Calc
    {
        public static bool IsEven(int number)
        {
            return number % 2 == 0;
        }
        public static bool IsOdd(int number)
        {
            return number % 2 != 0;
        }
        public static bool IsPrime(int number)
        {
            if (number <= 1)
            {
                return false;
            }
            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }
            return true;

        }
        public static bool IsInFibonachi(int number)
        {
            if (number < 0)
            {
                return false;
            }
            else if (number >= 0 && number <= 1)
            {
                return true;
            }
            int a = 0;
            int b = 1;
            while (b < number)
            {
                int next;
                next = a + b;
                a = b;
                b = next;
                if (number == b)
                {
                    return true;
                }
            }
            return false;

        }
        public static int Add(int a, int b)
        {
            return a + b;
        }
        public static int Minus(int a, int b)
        {
            return a - b;
        }
        public static int Mult(int a, int b)
        {
            return a * b;
        }
    }
}
