using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9._1.Services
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
        public void LogIn(string password, string login)
        {
            if (Password == password && Login == login )
            {
                Console.WriteLine("User Succecful logined");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("WRONG NUMBER");
                Console.ResetColor();
                
            }
        }
        public void CheckUser(string password, string login, UserEnum userStatus)
        {
            if (Password == password && Login == login && UserStatus == userStatus)
            {
                Console.WriteLine("User successfully checked!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("User Error!!!");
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
