// GCD of Two
// GFG: https://www.geeksforgeeks.org/problems/gcd-of-two-numbers3459/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: Two integers, one per line. Print their nonnegative GCD.
// Example input: 48\n18 (\n = new line)
// Example output: 6
// Time: O(log(min(a,b))) for positive a,b; Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        long a = Math.Abs((long)int.Parse(Console.ReadLine()));
        long b = Math.Abs((long)int.Parse(Console.ReadLine()));
        while (b != 0)
        {
            long remainder = a % b;
            a = b;
            b = remainder;
        }
        Console.WriteLine(a);
    }
}
