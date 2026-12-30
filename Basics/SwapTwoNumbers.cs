// Swap Two Numbers
// GFG: https://www.geeksforgeeks.org/problems/swap-the-numbers/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: Two integers, one per line. Print the swapped pair.
// Example input: 5\n8 (\n = new line)
// Example output: 8 5
// Time: O(1); Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine(a + " " + b);
    }
}
