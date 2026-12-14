using System;
using System.Text;
using Lesson_5.Models;

namespace Lesson_5
{
    public class CP
    {
        public int x { get; set; }
        public int y { get; set; }
    }
    public struct SP
    {
        public int x { get; set; }
        public int y { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Complex complex1 = new Complex() { Re = 5, Im = 3 };
            Complex complex2 = new Complex() { Re = 1, Im = 2 };
            Console.WriteLine($"++ : {complex1++}");
            Console.WriteLine($"++ : {++complex1}");
            Console.WriteLine($"-- : {complex1--}");
            Console.WriteLine($"({complex1}) + ({complex2}) = {complex1 + complex2}");
            Console.WriteLine($"({complex1}) - ({complex2}) = {complex1 - complex2}");
            Console.WriteLine($"({complex1}) + 3 = {complex1 + 3}");
            Console.WriteLine($"3 + ({complex1}) = {3 + complex1}");
            Console.WriteLine($"({complex1}) * ({complex2}) = {complex1 * complex2}");
            Console.WriteLine($"({complex1}) * 3 = {complex1 * 3}");
            Console.WriteLine($"({complex1}) > ({complex2}) = {complex1 > complex2}");
            Console.WriteLine($"({complex1}) < ({complex2}) = {complex1 < complex2}");
            Console.WriteLine($"({complex1}) >= ({complex2}) = {complex1 >= complex2}");
            Console.WriteLine($"({complex1}) <= ({complex2}) = {complex1 <= complex2}");
            Console.WriteLine($"({complex1}) == ({complex2}) = {complex1 == complex2}");
            Console.WriteLine($"({complex1}) != ({complex2}) = {complex1 != complex2}");
            if (complex1)
            {
                Console.WriteLine("Це комплексне число!!");
            }
            if (complex1 && complex2)
            {
                Console.WriteLine("Це комплексне число!!");
            }
            if (complex1 | complex2)
            {
                Console.WriteLine("Це комплексне число!!");
            }
            Console.WriteLine("--------------------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            CP cP = new CP() { x = 5, y = 3 };
            CP cP1 = new CP() { x = 10, y = 10 };
            CP cP2 = cP1;
            Console.WriteLine($"{ReferenceEquals(cP, cP1)} ");
            Console.WriteLine($"{ReferenceEquals(cP1, cP2)} ");
            SP sP = new SP() { x = 10, y = 10 };
            SP sp1 = sP;
            Console.WriteLine($"{ReferenceEquals(sp1, sP)}");
            Console.WriteLine($"{ReferenceEquals(sP, sP)}");
            object a = 5;
            int b = (int)a;




















            try
            {
            }
            catch (DivideByZeroException ex)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
