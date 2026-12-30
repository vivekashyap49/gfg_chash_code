// Array End Insert
// https://www.geeksforgeeks.org/problems/array-insert-at-end/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<int> arr = new List<int>(Array.ConvertAll(input, int.Parse));
        int val = int.Parse(Console.ReadLine());
        new Solution().insertAtEnd(arr, val);
        Console.WriteLine(string.Join(" ", arr));
    }
}

class Solution
{
    public void insertAtEnd(List<int> arr, int val)
    {
        arr.Add(val);
    }
}
