// GFG Problem: Swap Two Numbers
// https://www.geeksforgeeks.org/problems/swap-the-numbers/1
// Task: Exchange a and b and print the updated values.
// Example 1: 1 2 -> 2 1
// Example 2: 6 7 -> 7 6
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

        int temp = a;
        a = b;
        b = temp;

        Console.WriteLine(a + " " + b);
    }
}
