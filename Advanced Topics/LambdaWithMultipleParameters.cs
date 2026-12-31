// Lambda with Multiple Parameters
// Provisional: exact C# problem contract unverified.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);
        Func<int, int, int> add = (x, y) => x + y;
        Console.WriteLine(add(a, b));
    }
}
