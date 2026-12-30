// Abstraction in OOPs
// Provisional: exact C# problem contract unavailable.
using System;
using System.Globalization;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        string color = input[0];
        double side = double.Parse(input[1], CultureInfo.InvariantCulture);
        Square square = new Square(color, side);
        Shape shape = square;
        Console.WriteLine(square.getColor() + " " + square.getArea().ToString("0.0########", CultureInfo.InvariantCulture));
        Console.WriteLine(shape.getColor() + " " + shape.getArea().ToString("0.0########", CultureInfo.InvariantCulture));
    }
}

abstract class Shape
{
    private string color;

    public Shape(string color)
    {
        this.color = color;
    }

    public string getColor()
    {
        return color;
    }

    public abstract double getArea();
}

class Square : Shape
{
    private double side;

    public Square(string color, double side) : base(color)
    {
        this.side = side;
    }

    public override double getArea()
    {
        return side * side;
    }
}
