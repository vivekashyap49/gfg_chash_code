// Sort in Descending
// https://www.geeksforgeeks.org/problems/sort-in-descending--141631/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' ',
            StringSplitOptions.RemoveEmptyEntries), int.Parse);
        new Solution().sortDescending(arr);
        Console.WriteLine(string.Join(" ", arr));
    }
}

class Solution
{
    public void sortDescending(int[] arr)
    {
        Array.Sort(arr, (a, b) => b.CompareTo(a));
    }
}
