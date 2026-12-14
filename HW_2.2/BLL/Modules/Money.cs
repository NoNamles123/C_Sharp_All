using System;

namespace BLL.Modules
{
    public class Money
    {
        private decimal amount;
        public Money(decimal amount)
        {
            if (amount < 0)
            {
                throw new Exception("Банкрут");
            }

            this.amount = Math.Round(amount, 2);
        }
        public static Money operator +(Money a, Money b)
        {
            return new Money(a.amount + b.amount);
        }

        public static Money operator +(Money a, decimal b)
        {
            return new Money(a.amount + b);
        }
        public static Money operator -(Money a, Money b)
        {
            return new Money(a.amount - b.amount);
        }

        public static Money operator /(Money a, int b)
        {
            return new Money(a.amount / b);
        }

        public static Money operator *(Money a, int b)
        {
            return new Money(a.amount * b);
        }

        public static Money operator ++(Money a)
        {
            return new Money(a.amount + 0.01m);
        }

        public static Money operator --(Money a)
        {
            return new Money(a.amount - 0.01m);
        }

        public static bool operator <(Money a, Money b)
        {
            return a.amount < b.amount;
        }

        public static bool operator >(Money a, Money b)
        {
            return a.amount > b.amount;
        }

        public static bool operator ==(Money a, Money b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;

            return a.amount == b.amount;
        }

        public static bool operator !=(Money a, Money b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            return obj is Money money && this == money;
        }

        public override int GetHashCode()
        {
            return amount.GetHashCode();
        }

        public override string ToString()
        {
            return $"{amount:F2} грн.";
        }
    }
}