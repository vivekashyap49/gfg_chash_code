// Day Before n Days
// https://www.geeksforgeeks.org/problems/days-before-n-days/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int d = int.Parse(input[0]);
        int n = int.Parse(input[1]);
        Console.WriteLine(new Solution().nthDay(d, n));
    }
}

class Solution
{
    public int nthDay(int d, int n)
    {
        return (d - n % 7 + 7) % 7;
    }
}
