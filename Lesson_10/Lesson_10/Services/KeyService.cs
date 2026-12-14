using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_10.Services
{
    internal class KeyService
    {
        public void Test(object sender, KeyEventArgs args)
        {
            Console.WriteLine($"Test Method, You pressed: {args.KeyInfo.Key}");
        }
        public void IsLetter(object sender, KeyEventArgs args)
        {
            if (args.KeyInfo.Key >= ConsoleKey.A && args.KeyInfo.Key <= ConsoleKey.Z)
            {
                Console.WriteLine($"ITS A LETTER!");
            }
            else
            {
                Console.WriteLine($"ITS NOT A LETTER!");
            }
        }
        public void ChangeCollor(object sender, KeyEventArgs args)
        {
            if (args.KeyInfo.Key == ConsoleKey.R)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else if (args.KeyInfo.Key == ConsoleKey.G)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else if (args.KeyInfo.Key == ConsoleKey.B)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }
            else if (args.KeyInfo.Key == ConsoleKey.Y)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else if (args.KeyInfo.Key == ConsoleKey.C)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (args.KeyInfo.Key == ConsoleKey.M)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
            }
            else if (args.KeyInfo.Key == ConsoleKey.W)
            {
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public void OpenProgram(object sender, KeyEventArgs args)
        {
            if (args.KeyInfo.Key == ConsoleKey.N)
            {
                System.Diagnostics.Process.Start("notepad.exe");
            }
            else if (args.KeyInfo.Key == ConsoleKey.K)
            {
                System.Diagnostics.Process.Start("calc.exe");
            }
            else if (args.KeyInfo.Key == ConsoleKey.E)
            {
                System.Diagnostics.Process.Start("explorer.exe");
            }
            else if (args.KeyInfo.Key == ConsoleKey.P)
            {
                System.Diagnostics.Process.Start("MSpaint.exe");
            }
        }
    }
}
