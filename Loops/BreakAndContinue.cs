// Break and Continue
// https://www.geeksforgeeks.org/problems/print-numbers-with-specific-conditions/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        List<int> result = new Solution().printNumbers(n);
        Console.WriteLine(string.Join(" ", result));
    }
}

class Solution
{
    public List<int> printNumbers(int n)
    {
        List<int> result = new List<int>();
        for (int i = 1; i <= n; i++)
        {
            if (i % 7 == 0) break;
            if (i % 3 == 0) continue;
            result.Add(i);
        }
        return result;
    }
}
