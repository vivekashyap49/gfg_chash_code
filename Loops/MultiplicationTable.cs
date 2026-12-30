// Multiplication Table
// https://www.geeksforgeeks.org/problems/print-table0303/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        List<int> table = new Solution().getTable(n);
        Console.WriteLine(string.Join(" ", table));
    }
}

class Solution
{
    public List<int> getTable(int n)
    {
        List<int> table = new List<int>();
        for (int i = 1; i <= 10; i++)
        {
            table.Add(n * i);
        }
        return table;
    }
}
