// Method Overloading
// Provisional: exact C# problem contract unavailable.
using System;
using System.Globalization;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);
        int c = int.Parse(input[2]);
        double x = double.Parse(input[3], CultureInfo.InvariantCulture);
        double y = double.Parse(input[4], CultureInfo.InvariantCulture);
        Calculator calc = new Calculator();
        Console.WriteLine(calc.sum(a, b));
        Console.WriteLine(calc.sum(a, b, c));
        Console.WriteLine(calc.sum(x, y).ToString("0.0########", CultureInfo.InvariantCulture));
    }
}

class Calculator
{
    public int sum(int a, int b)
    {
        return a + b;
    }

    public int sum(int a, int b, int c)
    {
        return a + b + c;
    }

    public double sum(double x, double y)
    {
        return x + y;
    }
}
