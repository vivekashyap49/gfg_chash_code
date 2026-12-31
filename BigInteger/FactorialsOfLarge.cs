// Factorials of Large
// https://www.geeksforgeeks.org/problems/factorials-of-large-numbers2508/1
using System;
using System.Numerics;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        List<int> digits = new Solution().factorial(n);
        Console.WriteLine(string.Join("", digits));
    }
}

class Solution
{
    public List<int> factorial(int n)
    {
        BigInteger result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }

        List<int> digits = new List<int>();
        foreach (char ch in result.ToString())
        {
            digits.Add(ch - '0');
        }
        return digits;
    }
}
