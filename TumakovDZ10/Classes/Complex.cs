namespace TumakovDZ10.Classes
{
    public class Complex
    {
        public double Real { get; }
        public double Imaginary { get; }

        public Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }
        // Сложение
        public static Complex operator +(Complex a, Complex b)
            => new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
        // Вычитание
        public static Complex operator -(Complex a, Complex b)
            => new Complex(a.Real - b.Real, a.Imaginary - b.Imaginary);
        // Умножение
        public static Complex operator *(Complex a, Complex b)
            => new Complex(
                a.Real * b.Real - a.Imaginary * b.Imaginary,
                a.Real * b.Imaginary + a.Imaginary * b.Real
            );
        // Равенство
        public static bool operator ==(Complex a, Complex b)
            => a.Real == b.Real && a.Imaginary == b.Imaginary;

        public static bool operator !=(Complex a, Complex b) => !(a == b);

        public override bool Equals(object obj) => obj is Complex other && this == other;
        public override int GetHashCode()
        {
            return (Real, Imaginary).GetHashCode();
        }
        public override string ToString()
        {
            if (Imaginary == 0) return Real.ToString();
            if (Real == 0) return $"{Imaginary}i";
            if (Imaginary < 0) return $"{Real}{Imaginary}i";
            return $"{Real}+{Imaginary}i";
        }
    }
}
