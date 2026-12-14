using Lesson_10.Models;
using Lesson_10.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Lesson_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            //WorkWithSession();
            WorkWithKeys();
        }

        private static void WorkWithKeys()
        {
            KeyClass keyClass = new KeyClass();
            KeyService keyService = new KeyService();
            keyClass.keyPressEvent += keyService.ChangeCollor;
            keyClass.keyPressEvent += keyService.Test;
            keyClass.keyPressEvent += keyService.IsLetter;
            keyClass.keyPressEvent += keyService.OpenProgram;
            while (true)
            {
                Console.WriteLine("Press any key :");
                ConsoleKeyInfo consoleKey = Console.ReadKey();
                Console.WriteLine();
                keyClass.KeyPress(new KeyEventArgs() { KeyInfo = consoleKey });
                if (consoleKey.Key == ConsoleKey.Escape)
                {
                    break;
                }
            }
        }
        #region WorkWithSession
        //private static void WorkWithSession()
        //{
        //    List<Students> students = new List<Students>();
        //    students.Add(new Students() { Name = "Homer", LastName = "Simpson" });
        //    students.Add(new Students() { Name = "Harry", LastName = "Potter" });
        //    students.Add(new Students() { Name = "Robert", LastName = "Douson" });

        //    Teacher teacher = new Teacher() { Name = "Neo", LastName = "Anderson" };

        //    Session session = new Session() { Season = "Summer" };

        //    MessageBoxResult result = MessageBox.Show("Can Start Sesion?", "start",
        //        MessageBoxButton.YesNo, MessageBoxImage.Question);

        //    if (result == MessageBoxResult.Yes)
        //    {
        //        LoadingExam();

        //        foreach (Students st in students)
        //        {
        //            session.examEvent += st.StartExamEvent;
        //            session.examEvent += st.EndExamEvent;
        //        }

        //        session.Exam(new ExamEventArgs()
        //        {
        //            Task = "C#",
        //            Time = DateTime.Now,
        //            GetTeacher = teacher
        //        });
        //    }
        //}

        //private static void LoadingExam()
        //{
        //    string load1 = "    ----------------------\n" +
        //                   "    |                    |\n" +
        //                   "    ----------------------";

        //    string load2 = "    ----------------------\n" +
        //                   "    |####                |\n" +
        //                   "    ----------------------";

        //    string load3 = "    ----------------------\n" +
        //                   "    |########            |\n" +
        //                   "    ----------------------";

        //    string load4 = "    ----------------------\n" +
        //                   "    |############        |\n" +
        //                   "    ----------------------";

        //    string load5 = "    ----------------------\n" +
        //                   "    |################    |\n" +
        //                   "    ----------------------";

        //    string load6 = "    ----------------------\n" +
        //                   "    |####################|\n" +
        //                   "    ----------------------";

        //    string happyDog = "^-^\n" +
        //                      "(**)\n" +
        //                      "--\n" +
        //                      " | ";

        //    for (int i = 0; i < 7; i++)
        //    {
        //        Console.WriteLine();

        //        switch (i)
        //        {
        //            case 0:
        //                Console.WriteLine(load1);
        //                break;
        //            case 1:
        //                Console.WriteLine(load2);
        //                break;
        //            case 2:
        //                Console.WriteLine(load3);
        //                break;
        //            case 3:
        //                Console.WriteLine(load4);
        //                break;
        //            case 4:
        //                Console.WriteLine(load5);
        //                break;
        //            case 5:
        //                Console.WriteLine(load6);
        //                break;
        //            case 6:
        //                Console.WriteLine(happyDog);
        //                break;
        //        }

        //        Thread.Sleep(4000);
        //        Console.Clear();
        //    }
        //}
        #endregion
    }
}