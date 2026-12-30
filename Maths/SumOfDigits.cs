// Sum of Digits
// GFG: https://www.geeksforgeeks.org/problems/sum-of-digits1742/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: One integer. Print the sum of its decimal digits, ignoring the sign.
// Example input: 1234 (\n = new line)
// Example output: 10
// Time: O(d), d = number of digits; Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        long n = Math.Abs((long)int.Parse(Console.ReadLine()));
        int sum = 0;
        while (n > 0)
        {
            sum += (int)(n % 10);
            n /= 10;
        }
        Console.WriteLine(sum);
    }
}
