// Sort Strings Ignoring Case
// https://www.geeksforgeeks.org/problems/comparator-sort-strings/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        string[] arr = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        new Solution().sortByComparator(arr);
        Console.WriteLine(string.Join(" ", arr));
    }
}

class Solution
{
    public void sortByComparator(string[] arr)
    {
        Array.Sort(arr, StringComparer.OrdinalIgnoreCase);
    }
}
