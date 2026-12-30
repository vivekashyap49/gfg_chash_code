// GFG Problem: Bitwise Operators
// https://www.geeksforgeeks.org/problems/bitwise-operators-1597314674--135255/1
// Task: Compute a XOR a, c XOR b, a AND b, and bitwise NOT of c XOR b.
// Example 1: 1 2 3 -> 0 1 0 -2
// Example 2: 4 5 6 -> 0 3 4 -4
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

        int d = a ^ a;
        int e = c ^ b;
        int f = a & b;
        int g = ~e;

        Console.WriteLine(d + " " + e + " " + f + " " + g);
    }
}
