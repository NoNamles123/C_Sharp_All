using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8._2.Calc
{
    internal class CalcLogic
    {
        public void Run()
        {
            ParneOrNeparne check = null;
            check += Calc.IsEven;
            Console.WriteLine(check.Invoke(10));
        }
    }
}
