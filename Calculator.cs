using System;
using System.Collections.Generic;
using System.Text;

namespace AsynchronousCallsLecture
{
    internal class Calculator : ICalculator
    {
        public double Add(double a, double b)
        {
            return a + b;
        }
        public double Subtract(double a, double b)
        {
            return a - b;
        }
        public double Multiply(double a, double b)
        {
            return a * b;
        }
        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return a / b;
        }
        public double Power(double a, double b)
        {
            return Math.Pow(a, b);
        }
        public double SquareRoot(double a)
        {
            if (a < 0)
            {
                throw new ArgumentException("Cannot compute square root of a negative number.");
            }
            return Math.Sqrt(a);
        }

    }
}
