using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.Models
{
    internal class Bank
    {
        public const string BankName = "OOOBNal";
        public readonly int EDRPO;
        public Bank()
        {
            EDRPO = 12345678;
        }
        public Bank(int edrpo)
        {
            EDRPO = edrpo;
        }
        public static long balance;
        static Bank()
        {
            balance = 1000;
        }
        public override string ToString()
        {
            return $"Bank: {BankName}, EDRPO: {EDRPO}, Balance: {balance}";
        }
    }
}
