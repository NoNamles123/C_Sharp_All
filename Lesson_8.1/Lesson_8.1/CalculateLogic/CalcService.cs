using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lesson_8._1.CalculateLogic
{
    public delegate int CalcDelegate(int a, int b);
    public delegate T NewCalcDelegate<T>(T a, T b);

    internal class CalcService
    {
        private NewCalcDelegate<double> _delegateCalc;

        public void Run()
        {
            //TestMethod();
            while (true)
            {
                double a, b;
                string exp;

                InitArg(out a, out b, out exp);
                InitExpr(exp);

                Console.WriteLine($"Rez = {_delegateCalc.Invoke(a, b)}");

                ConsoleKeyInfo key = Console.ReadKey();

                if (key.Key == ConsoleKey.Escape)
                    break;

                Thread.Sleep(500);
                ClearAll();
            }
        }

        private void InitExpr(string exp)
        {
            switch (exp[0])
            {
                case '+':
                    _delegateCalc += Calc.Add;
                    break;

                case '-':
                    _delegateCalc += Calc.Subtract;
                    break;

                case '*':
                    _delegateCalc += Calc.Multiply;
                    break;

                case '/':
                    _delegateCalc += Calc.Divide;
                    break;
            }
        }

        private void InitArg(out double a, out double b, out string exp)
        {
            Console.Write("A = ");
            a = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("expresion-> ");
            exp = Console.ReadLine();

            Console.WriteLine("B = ");
            b = Convert.ToDouble(Console.ReadLine());
        }

        private void ClearAll()
        {
            Console.Clear();

            _delegateCalc -= Calc.Add;
            _delegateCalc -= Calc.Subtract;
            _delegateCalc -= Calc.Multiply;
            _delegateCalc -= Calc.Divide;
        }

        private void TestMethod()
        {
            CalcDelegate calcDelegate = null;

            calcDelegate += Calc.Add;
            calcDelegate += Calc.Subtract;
            calcDelegate += Calc.Multiply;
            calcDelegate += Calc.Divide;

            foreach (CalcDelegate item in calcDelegate.GetInvocationList())
            {
                Console.WriteLine(item.Invoke(10, 5));
            }
        }
    }
}