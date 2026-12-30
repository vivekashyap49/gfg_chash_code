// Static Method
// Provisional: exact C# problem contract unavailable.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);
        Console.WriteLine(Addition.add(a, b));
    }
}

class Addition
{
    public static int add(int a, int b)
    {
        return a + b;
    }
}
