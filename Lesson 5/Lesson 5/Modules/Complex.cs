using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_5.Models
{
        internal class Complex
    {
        public double Re { get; set; }
        public double Im { get; set; }

        public override string ToString()
        {
            return $"{Re} + {Im}i";
        }

        public static Complex operator ++(Complex c)
        {
            c.Re++;
            c.Im++;
            return c;
        }

        public static Complex operator --(Complex c)
        {
            c.Re--;
            c.Im--;
            return c;
        }

        public static Complex operator +(Complex c1, Complex c2)
        {
            return new Complex { Re = c1.Re + c2.Re, Im = c1.Im + c2.Im };
        }

        public static Complex operator -(Complex c1, Complex c2)
        {
            return new Complex { Re = c1.Re - c2.Re, Im = c1.Im - c2.Im };
        }

        public static Complex operator +(Complex c1, int n)
        {
            return new Complex { Re = c1.Re + n, Im = c1.Im };
        }

        public static Complex operator +(int n, Complex c1)
        {
            return c1 + n;
        }

        public static Complex operator *(Complex c1, Complex c2)
        {
            return new Complex()
            {
                Re = (c1.Re * c2.Re) - (c1.Im * c2.Im),
                Im = (c1.Re * c2.Im) + (c1.Im * c2.Re)
            };
        }

        public static Complex operator *(Complex c1, int n)
        {
            return new Complex { Re = c1.Re * n, Im = c1.Im * n };
        }
        public static bool operator >(Complex c1, Complex c2)
        {
            return GetMod(c1) > GetMod(c2);
        }
        public static bool operator <(Complex c1, Complex c2)
        {
            return GetMod(c1) < GetMod(c2);
        }
        public static bool operator >=(Complex c1, Complex c2)
        {
            return GetMod(c1) >= GetMod(c2);
        }
        public static bool operator <=(Complex c1, Complex c2)
        {
            return GetMod(c1) <= GetMod(c2);
        }
        public static bool operator !=(Complex c1, Complex c2)
        {
            return GetMod(c1) != GetMod(c2);
        }
        public static bool operator ==(Complex c1, Complex c2)
        {
            return GetMod(c1) == GetMod(c2);
        }
        public static double GetMod(Complex c1)
        {
            return Math.Sqrt(Math.Pow(c1.Re, 2) + Math.Pow(c1.Im, 2));
        }
        public static bool operator true(Complex c)
        {
            return c.Im != 0;
        }

        public static bool operator false(Complex c)
        {
            return c.Im == 0;
        }

        public static Complex operator &(Complex c1, Complex c2)
        {
            if (c1.Im != 0 && c2.Im != 0)
            {
                return c2;
            }

            return new Complex();
        }

        public static Complex operator |(Complex c1, Complex c2)
        {
            if (c1.Im != 0 || c2.Im != 0)
            {
                return c2;
            }

            return new Complex();
        }
    }
}
