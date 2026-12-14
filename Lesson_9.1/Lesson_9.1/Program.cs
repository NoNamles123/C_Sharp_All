using Lesson_9._1.Services;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9._1
{
    //public delegate void SomeDel();
    internal class Program
    {
        static void Main(string[] args)
        {
            // WorkWithDelegate();
            WorkWithAnonimDelegate();
        }
        #region WorkWithAnonimDelegate
        private static void WorkWithAnonimDelegate()
        {

            Action<string> action = delegate(string password) 
            {
                if (password == "1234")
                {
                    Console.WriteLine("Hello Admin!!!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Password Error!!!!");
                    Console.ResetColor();
                }
            };
            action.Invoke("1234");
            ///////////////
        }
        #endregion
        #region WorkWithDelegate
        private static void WorkWithDelegate()
        {
            //SomeDel someDel = new SomeDel(TestMethod);
            //Action action = new Action(TestMethod);
            //action.Invoke();
            User user = new User() { Login = "Neo", Password = "1234", UserStatus = UserEnum.Admin };
            Action<string> action = new Action<string>(user.CheckPassword);
            action += user.SendMessage;
            (action.GetInvocationList()[0] as Action<string>).Invoke("1234");
            /////////
            Action<string, string> action1 = new Action<string, string>(user.LogIn);
            action1.Invoke("1234", "Neo");
            ////////
            Action<string, string, UserEnum> atction2 = new Action<string, string, UserEnum>(user.CheckUser);
            atction2.Invoke("1234", "Neo", UserEnum.Admin);
            ////////////
            Func<int> func = new Func<int>(SomeTest);
            int rez = func.Invoke();
            Console.WriteLine(rez);
            ///////////////
            Func<int, int, int> func1 = new Func<int, int, int>(Add);
            Console.WriteLine(func1.Invoke(5, 2));
            //////////////
            Func<int, int, double> func2 = new Func<int, int, double>(Div);
            double rez2 = func2.Invoke(7, 2);
            Console.Write(rez2);
            //////////////
            Predicate<User> predicate = new Predicate<User>(IsTrue);
            Console.WriteLine(predicate.Invoke(user));
        }
        #endregion
        #region NoNeeded
        private static void TestMethod()
        {
            Console.WriteLine("Test");
        }
        private static int SomeTest()
        {
            return 0;
        }
        private static int Add(int a, int b)
        {
            return a + b;
        }
        private static double Div(int a, int b)
        {
            return (double) a / b;
        }
        public static bool IsTrue(User user)
        {
            return !String.IsNullOrEmpty(user.Login) && !String.IsNullOrEmpty(user.Password);
        }
        #endregion
    }
}
