using System;
using System.Collections.Generic;
using System.Text;

namespace AsynchronousCallsLecture
{
    internal interface ICalculator
    {
        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
        double Power(double a, double b);
        double SquareRoot(double a);

    }
}
