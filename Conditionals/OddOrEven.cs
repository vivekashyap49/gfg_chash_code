// Odd or Even
// GFG: https://www.geeksforgeeks.org/problems/odd-or-even3618/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: One integer. Print Odd or Even.
// Example input: 7 (\n = new line)
// Example output: Odd
// Time: O(1); Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        if (n % 2 == 0)
            Console.WriteLine("Even");
        else
            Console.WriteLine("Odd");
    }
}
