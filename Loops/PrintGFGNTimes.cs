// Print GFG n times
// https://www.geeksforgeeks.org/problems/print-gfg-n-times/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        new Solution().printGfg(n);
    }
}

class Solution
{
    public void printGfg(int n)
    {
        for (int i = 0; i < n; i++)
        {
            if (i > 0) Console.Write(" ");
            Console.Write("GFG");
        }
    }
}
