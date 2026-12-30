// GFG Problem: Arithmetic Operators
// https://www.geeksforgeeks.org/problems/arithmetic-operators/1
// Task: Print sum, difference, product, floating quotient (3 decimals), integer quotient and remainder.
// Example 1: 1 2 -> 3 -1 2 0.500 0 1
// Example 2: 3 4 -> 7 -1 12 0.750 0 3
// Complexity: O(1) Time and auxiliary space.
// Standalone C# practice version; match the live GFG editor template before submitting.

using System;
using System.Globalization;

class GFG
{
    static void Main(string[] args)
    {
        // Read whitespace-separated input, on one or multiple lines.
        string[] values = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        int x = int.Parse(values[0]);
        int y = int.Parse(values[1]);

        int p = x + y;
        int q = x - y;
        int r = x * y;
        double s = (double)x / y;
        int t = x / y;
        int u = x % y;

        // The newer six-operation statement includes floating-point division.
        // For the older five-operation template, omit s from the output.
        Console.WriteLine(p + " " + q + " " + r + " " +
            s.ToString("F3", CultureInfo.InvariantCulture) + " " + t + " " + u);
    }
}
