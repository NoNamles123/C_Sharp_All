using Lesson_8._1.CalculateLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8._1
{
    public delegate void MyDelegate();
    public delegate void UserDel(string str);
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            //WorkWithDelegates();
            /////////////////////////////////////
            //CalcService calcService = new CalcService();
            //calcService.Run();
            /////////////////////////////////////
            WorkWithUsers();
        }

        private static void WorkWithUsers()
        {
            User user = new User() { Login = "Neo", Password = "1234", UserStatus =UserEnum.Admin};
            UserDel userDel = new UserDel(user.CheckPassword);
            userDel += user.SendMessage;
            (userDel.GetInvocationList()[0] as UserDel).Invoke("1234");
            (userDel.GetInvocationList()[1] as UserDel).Invoke("Hello World ");
        }

        #region test delegate
        static void WorkWithDelegates()
        {
            //MyDelegate myDelegate = new MyDelegate(Test);
            MyDelegate myDelegate = null;
            myDelegate += Test;
            myDelegate += Test;
            myDelegate += Test2;
            myDelegate += Test3;
            myDelegate += Test4;
            //1myDelegate();
            myDelegate.Invoke();
            foreach (var item in myDelegate.GetInvocationList())
            {
                Console.WriteLine($"Method: {item.Method}");
            }
            Console.WriteLine(myDelegate.GetInvocationList()[0].Method.Name);
            Console.WriteLine(myDelegate.GetInvocationList()[0].Method.ReturnType);
            Console.WriteLine(myDelegate.GetInvocationList()[0].Method.Attributes);
        }
        public static void Test()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Test");
            Console.ResetColor();
        }
        public static void Test2()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Test2");
            Console.ResetColor();
        }
        public static void Test3()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Test3");
            Console.ResetColor();
        }
        public static void Test4()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Test4");
            Console.ResetColor();
        }
        #endregion
    }
}
