// Reverse Digits
// GFG: https://www.geeksforgeeks.org/problems/reverse-digit0316/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: One nonnegative integer whose reversal fits in long. Print the reversed integer.
// Example input: 1200 (\n = new line)
// Example output: 21
// Time: O(d), d = number of digits; Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        long n = long.Parse(Console.ReadLine());
        long reversed = 0;
        while (n > 0)
        {
            reversed = reversed * 10 + n % 10;
            n /= 10;
        }
        Console.WriteLine(reversed);
    }
}
