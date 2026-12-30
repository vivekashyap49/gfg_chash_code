// GFG Problem: Last Digit of Number
// https://www.geeksforgeeks.org/problems/last-digit-of-a-number--145429/1
// Task: Print the final decimal digit of the integer, ignoring its sign.
// Example 1: 10 -> 0
// Example 2: 9768 -> 8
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

        long n = long.Parse(values[0]);

        // Apply Abs after remainder to avoid overflow at long.MinValue.
        Console.WriteLine(Math.Abs(n % 10));
    }
}
