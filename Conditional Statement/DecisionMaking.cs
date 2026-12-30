// GFG Problem: Decision Making
// https://www.geeksforgeeks.org/problems/decision-making/1
// Task: Compare n and m; print less, equal or greater for n relative to m.
// Example 1: 4 8 -> less
// Example 2: 8 4 -> greater
// Time Complexity: O(1) | Auxiliary Space: O(1) for fixed-width input.
// Standalone practice version; adapt to the actual GFG editor template if needed.

using System;

class GFG
{
    static void Main(string[] args)
    {
        // Accept input separated by spaces or new lines.
        string[] values = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        int n = int.Parse(values[0]);
        int m = int.Parse(values[1]);

        if (n < m)
        {
            Console.Write("less");
        }
        else if (n == m)
        {
            Console.Write("equal");
        }
        else
        {
            Console.Write("greater");
        }
    }
}
