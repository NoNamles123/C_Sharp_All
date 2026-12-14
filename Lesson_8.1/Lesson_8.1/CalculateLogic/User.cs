using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8._1.CalculateLogic
{
    internal class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public UserEnum UserStatus { get; set; }
        public void CheckPassword(string password)
        {
            if (Password == password && UserStatus == UserEnum.Admin)
            {
                Console.WriteLine("Hello Admin!!!");
            }
            else if (Password == password && UserStatus == UserEnum.User)
            {
                Console.WriteLine("Hello user!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Password Error!!!!");
                Console.ResetColor();
            }
        }

        public void SendMessage(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                Console.WriteLine($"Send message -> {message}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Message Error!!!");
                Console.ResetColor();
            }
        }
    }
    public enum UserEnum
    {
        Admin,
        User,
        None
    }
}
