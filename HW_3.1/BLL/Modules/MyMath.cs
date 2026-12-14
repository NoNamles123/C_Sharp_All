using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Modules
{
    public class MyMath
    {
        public static string ConvertNumber(string number, int whatSystem, int toGoSystem)
        {

            return Convert.ToString(Convert.ToInt32(number, whatSystem), toGoSystem);
        }
        public static bool Calculate(string input)
        {
            Match match = Regex.Match(input, @"^\s*(-?\d+)\s*(<=|>=|==|!=|<|>)\s*(-?\d+)\s*$");
            if (!match.Success)
            {
                throw new ArgumentException("Неправильний вираз!");
            }
            int a = 0;
            string myOperator = "";
            int b = 0;
            a = int.Parse(match.Groups[1].Value);
            myOperator = match.Groups[2].Value;
            b = int.Parse(match.Groups[3].Value);

            switch (myOperator)
            {
                case ">":
                    return a > b;
                case "<":
                    return a < b;
                case ">=":
                    return a >= b;
                case "<=":
                    return a <= b;
                case "==":
                    return a == b;
                case "!=":
                    return a != b;
                default:
                    throw new ArgumentException("Неправильний оператор!");
            }
        }
    }
}
