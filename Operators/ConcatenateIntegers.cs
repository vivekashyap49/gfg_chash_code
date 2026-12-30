// GFG Problem: Concatenate Integers
// https://www.geeksforgeeks.org/problems/concatenate-integers/1
// Task: Join the decimal representations of a and b, rather than adding them.
// Example 1: 5 6 -> 56
// Example 2: 1 9 -> 19
// Complexity: O(1) for fixed-width integers. Time and auxiliary space.
// Standalone C# practice version; match the live GFG editor template before submitting.

using System;

class GFG
{
    static void Main(string[] args)
    {
        // Read whitespace-separated input, on one or multiple lines.
        string[] values = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        int a = int.Parse(values[0]);
        int b = int.Parse(values[1]);

        Console.WriteLine(a.ToString() + b.ToString());
    }
}
