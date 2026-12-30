// Generic Class Implementation
// Provisional: exact C# problem contract unavailable.
using System;

class GFG
{
    static void Main(string[] args)
    {
        int number = int.Parse(Console.ReadLine());
        string text = Console.ReadLine();
        Box<int> a = new Box<int>(number);
        Box<string> b = new Box<string>(text);
        Console.WriteLine(a.getValue());
        Console.WriteLine(b.getValue());
    }
}

class Box<T>
{
    private T value;

    public Box(T value)
    {
        this.value = value;
    }

    public T getValue()
    {
        return value;
    }
}
