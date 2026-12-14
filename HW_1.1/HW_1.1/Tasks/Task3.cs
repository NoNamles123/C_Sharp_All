using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_1._1.Tasks
{
    internal class Task3
    {
        public static void Run()
        {
            Console.Write("Введіть текст: ");
            string text = Console.ReadLine();
            // да це єдиний спосіб який я знаю і можу зроюити без ШІ
            string lower = "abcdefghijklmnopqrstuvwxyzабвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
            string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZАБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
            string result = "";
            bool newSentence = true;

            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];

                if (newSentence == true)
                {
                    for (int j = 0; j < lower.Length; j++)
                    {
                        if (symbol == lower[j])
                        {
                            symbol = upper[j];
                            newSentence = false;
                            break;
                        }
                        else if (symbol == upper[j])
                        {
                            newSentence = false;
                            break;
                        }
                    }
                }
                result += symbol;
                if (symbol == '.' || symbol == '!' || symbol == '?')
                {
                    newSentence = true;
                }
            }
            Console.WriteLine($"Результат: {result}");
        }
    }
}