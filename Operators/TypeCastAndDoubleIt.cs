// GFG Problem: Type Cast And Double It
// https://www.geeksforgeeks.org/problems/typecast-and-double-it--153103/1
// Task: Convert a digit string to an integer and print twice its value.
// Example 1: 5 -> 10
// Example 2: 12 -> 24
// Complexity: Depends on the number of digits; BigInteger parsing/formatting is not constant time. Storage scales with digits.
// Standalone C# practice version; match the live GFG editor template before submitting.

using System;
using System.Globalization;
using System.Numerics;

class GFG
{
    static void Main(string[] args)
    {
        // Read whitespace-separated input, on one or multiple lines.
        string[] values = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        string num = values[0];

        // BigInteger also handles values larger than int or long.
        BigInteger number = BigInteger.Parse(num, CultureInfo.InvariantCulture);

        Console.WriteLine(number * 2);
    }
}
