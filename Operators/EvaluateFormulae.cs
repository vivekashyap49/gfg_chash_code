// GFG Problem: Evaluate Formulae
// https://www.geeksforgeeks.org/problems/evaluate-formulae--133849/1
// Task: Evaluate (a + b) / c + d using integer division in one expression.
// Example 1: 10 4 7 9 -> 11
// Example 2: 5 6 8 9 -> 10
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
        int c = int.Parse(values[2]);
        int d = int.Parse(values[3]);

        Console.WriteLine((a + b) / c + d);
    }
}
