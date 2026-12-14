using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_1._1.Tasks
{
    internal class Task4
    {
        public static void Run()
        {
            Console.Write("Введіть текст: ");
            string text = Console.ReadLine();
            text += " ";

            Console.Write("Введіть неприпустимі слова: ");
            string[] badWords = Console.ReadLine().Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);
            int[] count = new int[badWords.Length];
            string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            letters += "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
            letters += "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
            letters += "0123456789";
            string result = "";
            string word = "";

            for (int i = 0; i < text.Length; i++)
            {
                bool isLetter = false;

                foreach (char letter in letters)
                {
                    if (text[i] == letter)
                    {
                        isLetter = true;
                        break;
                    }
                }

                if (isLetter == true)
                {
                    word += text[i];
                }
                else
                {
                    for (int j = 0; j < badWords.Length; j++)
                    {
                        if (word == badWords[j])
                        {
                            count[j]++;

                            string stars = "";

                            for (int k = 0; k < word.Length; k++)
                            {
                                stars += "*";
                            }

                            word = stars;
                            break;
                        }
                    }

                    result += word;
                    result += text[i];
                    word = "";
                }
            }

            Console.WriteLine("Результат:");
            Console.WriteLine($"{result}");
            Console.WriteLine("Статистика:");
            for (int i = 0; i < badWords.Length; i++)
            {
                Console.WriteLine($"{badWords[i]}: {count[i]} замін");
            }
        }
    }
}