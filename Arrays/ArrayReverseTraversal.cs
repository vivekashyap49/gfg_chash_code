// Array Reverse Traversal
// https://www.geeksforgeeks.org/problems/array-traversal-reverse/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(input, int.Parse);
        new Solution().arrayTraversalReverse(arr, arr.Length);
    }
}

class Solution
{
    public void arrayTraversalReverse(int[] arr, int n)
    {
        for (int i = n - 1; i >= 0; i--)
        {
            if (i < n - 1) Console.Write(" ");
            Console.Write(arr[i]);
        }
    }
}
