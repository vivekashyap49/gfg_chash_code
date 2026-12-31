// Sort Array
// https://www.geeksforgeeks.org/problems/sort-the-array0055/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' ',
            StringSplitOptions.RemoveEmptyEntries), int.Parse);
        new Solution().sortArr(arr);
        Console.WriteLine(string.Join(" ", arr));
    }
}

class Solution
{
    public void sortArr(int[] arr)
    {
        Array.Sort(arr);
    }
}
