// GFG Problem: AP Term
// https://www.geeksforgeeks.org/problems/ap-term--150919/1
// Task: Find the nth term of an arithmetic progression using a + (n - 1) * d.
// Example 1: 5 2 5 -> 13
// Example 2: 10 10 101 -> 1010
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

        long a = long.Parse(values[0]);
        long d = long.Parse(values[1]);
        long n = long.Parse(values[2]);

        long term = a + (n - 1) * d;

        Console.WriteLine(term);
    }
}
