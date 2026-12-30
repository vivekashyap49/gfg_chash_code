// Leap Year
// GFG: https://www.geeksforgeeks.org/problems/leap-year0943/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: One positive year. Print 1 for a leap year, otherwise 0.
// Example input: 1900 (\n = new line)
// Example output: 0
// Time: O(1); Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        int year = int.Parse(Console.ReadLine());
        if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
            Console.WriteLine(1);
        else
            Console.WriteLine(0);
    }
}
