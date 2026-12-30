// First Digit
// https://www.geeksforgeeks.org/problems/first-digit-of-a-number/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(new Solution().firstDigit(n));
    }
}

class Solution
{
    public int firstDigit(int n)
    {
        while (n >= 10 || n <= -10)
        {
            n /= 10;
        }
        return Math.Abs(n);
    }
}
