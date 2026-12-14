using Lesson4.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //WorkWithStruckture();
            //WorkWithClassStudent();
            //WorkWithStatic();
            WorkWithExceptions();
        }
        #region Exeptions
        private static void WorkWithExceptions()
        {
            try
            {
                int a = 10;
                int b = 2;
                Console.WriteLine(a / b);
                int[] arr = new int[5] { 1, 2, 3, 4, 5 };
                Console.WriteLine(arr[1]);
                Student student = new Student();
                //student = null;
                //Console.WriteLine(student.Name);
                MyExepction.TryMethod(1, 2, 3, 4, 8);

            }
            catch (MyExepction ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{ex.Message} ({ex.ExeptionTime}");
                Console.ResetColor();
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ІНДЕКС ВИХОДИТЬ З ПРЕДЕЛІВ МАСИВУ");
                Console.ResetColor();
            }
            catch (DivideByZeroException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ДІЛИТИ НА НУЛЬ НЕ МОЖНА");
                Console.ResetColor();
            }
            catch (NullReferenceException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ПОМИЛКА: СПРОБА ЗВЕРНУТИСЯ ДО NULL");
                Console.ResetColor();
            }

            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("Finally block executed.");
            }
        }
        #endregion
        private static void WorkWithStatic()
        {
            Bank bank = new Bank();
            Console.WriteLine(bank);
            Bank.balance = 23005200;
            Console.WriteLine(Bank.balance);
            Bank.balance = Bank.balance - 6000;
            Console.WriteLine(Bank.balance);
            Bank.balance = Bank.balance - 6120;
            Console.WriteLine(Bank.balance);
            Bank.balance += 1421;
            Console.WriteLine(Bank.balance);
            Bank.balance += 6062;
            Console.WriteLine(Bank.balance);
            Bank.balance -= 636;
            Console.WriteLine($"{bank} balance: {Bank.balance}");
        }

        public static void WorkWithClassStudent()
        {
            Student student1 = new Student() { Name = "Anderson", Lastname = "Johnson", Birthday = new DateTime(2000, 01, 01), };
            Student student2 = new Student() { Name = "Homer", Lastname = "Simpson", Birthday = new DateTime(1990, 01, 01), };
            Student student3 = new Student() { Name = "Stepan", Lastname = "Bandera", Birthday = new DateTime(1901, 01, 01), };
            Student student4 = new Student() { Name = "Borys", Lastname = "Jonsonyk", Birthday = new DateTime(1985, 04, 07), };
            Student student5 = new Student() { Name = "Adolf", Lastname = "Hitler", Birthday = new DateTime(1889, 04, 20), };
            //Student student2 = new Student("Jane", "Doe", DateTime.Now, "Computer Science");
            //student.Birthday = DateTime.Now;
            //student.Name = "Anderson";
            //student.Lastname = "Johnson";
            //Console.WriteLine("");
            Console.WriteLine(student1);
            Console.WriteLine(student2);
            Console.WriteLine(student3);
            Console.WriteLine(student4);
            Console.WriteLine(student5);
            Console.WriteLine(Student.count);
        }
        #region Structure
        public static void WorkWithStruckture()
        {
            Models.point2D p1 = new Models.point2D(1, 2);
            Models.point2D p2 = new Models.point2D(3, 4);
            p1.Print();
            p2.Print();
            Console.WriteLine($"відстань між точками: {p1.GetRez(p2)}");
        }
        #endregion
    }
}
