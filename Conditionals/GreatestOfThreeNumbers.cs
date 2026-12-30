// Greatest of Three Numbers
// GFG: https://www.geeksforgeeks.org/problems/greatest-of-three-numbers2520/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: Three integers, one per line. Print the largest.
// Example input: -5\n-2\n-2 (\n = new line)
// Example output: -2
// Time: O(1); Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        int greatest = a;
        if (b > greatest)
            greatest = b;
        if (c > greatest)
            greatest = c;
        Console.WriteLine(greatest);
    }
}
