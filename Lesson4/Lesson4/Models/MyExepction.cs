using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.Models
{
    internal class MyExepction : ApplicationException
    {
        private DateTime exeptionTime;
        public DateTime ExeptionTime { get => exeptionTime; }
        public MyExepction(string message): base(message)
        {

        }
        public static void TryMethod(params int[] args)
        {
            foreach(int el in args)
            {
                if (el % 2 == 0)
                {
                    throw new MyExepction("ПАРНІ ЗАБОРОНЕНІ");
                }
            }
        }
    }
}
