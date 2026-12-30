// GFG Problem: Compare Two Numbers
// https://www.geeksforgeeks.org/problems/compare-two-numbers/1
// Task: Print 1 if a is strictly greater than b; otherwise print 0.
// Example 1: 4 6 -> 0
// Example 2: 2 -9 -> 1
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

        if (a > b)
        {
            Console.WriteLine(1);
        }
        else
        {
            Console.WriteLine(0);
        }
    }
}
