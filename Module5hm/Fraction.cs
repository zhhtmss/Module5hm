using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module5hm
{
    public class Fraction
    {
        private int numerator;
        private int denominator;

        public int Numerator
        {
            get => numerator;
            set => numerator = value;
        }

        public int Denominator
        {
            get => denominator;
            set
            {
                if (value == 0)
                    throw new ArgumentException("Denominator cannot be zero");
                denominator = value;
            }
        }

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Denominator cannot be zero");

            this.numerator = numerator;
            this.denominator = denominator;
            Simplify();
        }

        private static int GCD(int a, int b)
        {
            int absA = a < 0 ? -a : a;
            int absB = b < 0 ? -b : b;

            while (absB != 0)
            {
                int temp = absB;
                absB = absA % absB;
                absA = temp;
            }
            return absA;
        }

        public void Simplify()
        {
            int gcd = GCD(numerator, denominator);
            numerator /= gcd;
            denominator /= gcd;

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
        }

        public static Fraction operator +(Fraction f1, Fraction f2)
        {
            int newNumerator = f1.numerator * f2.denominator + f2.numerator * f1.denominator;
            int newDenominator = f1.denominator * f2.denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        public static Fraction operator -(Fraction f1, Fraction f2)
        {
            int newNumerator = f1.numerator * f2.denominator - f2.numerator * f1.denominator;
            int newDenominator = f1.denominator * f2.denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        public static Fraction operator *(Fraction f1, Fraction f2)
        {
            int newNumerator = f1.numerator * f2.numerator;
            int newDenominator = f1.denominator * f2.denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        public static Fraction operator /(Fraction f1, Fraction f2)
        {
            if (f2.numerator == 0)
                throw new DivideByZeroException("Division by zero fraction");

            int newNumerator = f1.numerator * f2.denominator;
            int newDenominator = f1.denominator * f2.numerator;
            return new Fraction(newNumerator, newDenominator);
        }

        public static bool operator ==(Fraction f1, Fraction f2)
        {
            if (ReferenceEquals(f1, f2)) return true;
            if (f1 is null || f2 is null) return false;

            f1.Simplify();
            f2.Simplify();
            return f1.numerator == f2.numerator && f1.denominator == f2.denominator;
        }

        public static bool operator !=(Fraction f1, Fraction f2)
        {
            return !(f1 == f2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
            {
                this.Simplify();
                other.Simplify();
                return this.numerator == other.numerator && this.denominator == other.denominator;
            }
            return false;
        }

        public override int GetHashCode()
        {
            Simplify();
            return (numerator, denominator).GetHashCode();
        }

        public override string ToString()
        {
            if (denominator == 1)
                return numerator.ToString();
            return $"{numerator}/{denominator}";
        }

        public double ToDouble()
        {
            return (double)numerator / denominator;
        }
    }
}
