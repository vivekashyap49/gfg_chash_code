// GFG Problem: Bitwise Shift Operators
// https://www.geeksforgeeks.org/problems/bitwise-right-shift/1
// Task: Print a shifted right by b positions, then a shifted left by b positions.
// Example 1: 5 2 -> 1 20
// Example 2: 4 1 -> 2 8
// Complexity: O(1) Time and auxiliary space.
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

        int right = a >> b;
        int left = a << b;

        Console.WriteLine(right + " " + left);
    }
}
