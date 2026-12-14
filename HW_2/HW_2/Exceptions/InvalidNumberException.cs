using System;

namespace C__Homework_1.Exceptions
{
    internal class InvalidNumberException : Exception
    {
        public InvalidNumberException(string message) : base(message)
        {
        }
    }
}