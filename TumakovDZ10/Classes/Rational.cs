using System;

namespace TumakovDZ10.Classes
{
    public class Rational : IComparable<Rational>
    {
        private int numerator;
        private int denominator;

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю.");
            // Приводим к несократимой дроби
            int gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
            this.numerator = numerator / gcd;
            this.denominator = denominator / gcd;
            // Положительный знаменатель
            if (this.denominator < 0)
            {
                this.numerator = -this.numerator;
                this.denominator = -this.denominator;
            }
        }
        // НОД
        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        // Операторы сравнения
        public static bool operator ==(Rational a, Rational b) => a.Equals(b);
        public static bool operator !=(Rational a, Rational b) => !(a == b);

        public override bool Equals(object obj)
        {
            if (obj is Rational other)
                return this.numerator == other.numerator && this.denominator == other.denominator;
            return false;
        }

        public override int GetHashCode()
        {
            return (numerator, denominator).GetHashCode();
        }

        public static bool operator <(Rational a, Rational b) => a.CompareTo(b) < 0;
        public static bool operator >(Rational a, Rational b) => a.CompareTo(b) > 0;
        public static bool operator <=(Rational a, Rational b) => a.CompareTo(b) <= 0;
        public static bool operator >=(Rational a, Rational b) => a.CompareTo(b) >= 0;

        // Операторы
        public static Rational operator +(Rational a, Rational b)
            => new Rational(a.numerator * b.denominator + b.numerator * a.denominator, a.denominator * b.denominator);

        public static Rational operator -(Rational a, Rational b)
            => new Rational(a.numerator * b.denominator - b.numerator * a.denominator, a.denominator * b.denominator);

        public static Rational operator ++(Rational r) => r + new Rational(1, 1);
        public static Rational operator --(Rational r) => r - new Rational(1, 1);

        public static Rational operator *(Rational a, Rational b)
            => new Rational(a.numerator * b.numerator, a.denominator * b.denominator);

        public static Rational operator /(Rational a, Rational b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль.");
            return new Rational(a.numerator * b.denominator, a.denominator * b.numerator);
        }

        public static Rational operator %(Rational a, Rational b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль.");
            Rational quotient = new Rational((a.numerator * b.denominator) / (a.denominator * b.numerator), 1);
            return a - quotient * b;
        }

        // Преобразования типов
        public static explicit operator float(Rational r) => (float)r.numerator / r.denominator;
        public static explicit operator int(Rational r) => r.numerator / r.denominator;
        public static implicit operator Rational(int i) => new Rational(i, 1);

        // Метод ToString
        public override string ToString()
        {
            if (denominator == 1)
                return numerator.ToString();
            return $"{numerator}/{denominator}";
        }

        public int CompareTo(Rational other)
        {
            double a = (double)numerator / denominator;
            double b = (double)other.numerator / other.denominator;
            return a.CompareTo(b);
        }
    }
}
