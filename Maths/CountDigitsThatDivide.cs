// Count Digits that Divide
// GFG: https://www.geeksforgeeks.org/problems/count-digits5716/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: One positive integer. Count its nonzero digits that divide the original number.
// Example input: 1012 (\n = new line)
// Example output: 3
// Time: O(d), d = number of digits; Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        int original = n;
        int count = 0;
        while (n > 0)
        {
            int digit = n % 10;
            if (digit != 0 && original % digit == 0)
                count++;
            n /= 10;
        }
        Console.WriteLine(count);
    }
}
