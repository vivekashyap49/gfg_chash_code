// Function With Return
// https://www.geeksforgeeks.org/problems/function-with-return-value/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(new Solution().returnValueFunction(n));
    }
}

class Solution
{
    public int returnValueFunction(int n)
    {
        return n * 2;
    }
}
