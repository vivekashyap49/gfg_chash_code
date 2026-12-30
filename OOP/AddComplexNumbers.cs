// Add Complex Numbers
// Provisional: exact C# problem contract unavailable.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        Complex a = new Complex(int.Parse(input[0]), int.Parse(input[1]));
        Complex b = new Complex(int.Parse(input[2]), int.Parse(input[3]));
        Complex sum = a.Add(b);
        Console.WriteLine(sum.real + " " + sum.imaginary);
    }
}

class Complex
{
    public int real;
    public int imaginary;

    public Complex(int real, int imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    public Complex Add(Complex other)
    {
        return new Complex(real + other.real, imaginary + other.imaginary);
    }
}
