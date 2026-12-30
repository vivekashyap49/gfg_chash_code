// GFG Problem: Logical Operators
// https://www.geeksforgeeks.org/problems/logical-operators-1605596247--132814/1
// Task: Compute AND, OR, NOT of x, NOT of y; print lowercase Boolean values.
// Example 1: true false -> false true false true
// Example 2: true true -> true true false false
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

        bool x = bool.Parse(values[0]);
        bool y = bool.Parse(values[1]);

        bool p = x && y;
        bool q = x || y;
        bool r = !x;
        bool s = !y;

        Console.WriteLine(p.ToString().ToLowerInvariant() + " " +
            q.ToString().ToLowerInvariant() + " " +
            r.ToString().ToLowerInvariant() + " " +
            s.ToString().ToLowerInvariant());
    }
}
