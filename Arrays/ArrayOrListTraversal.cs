// Array or List Traversal
// https://www.geeksforgeeks.org/problems/array-traversal/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(input, int.Parse);
        new Solution().arrayTraversal(arr);
    }
}

class Solution
{
    public void arrayTraversal(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (i > 0) Console.Write(" ");
            Console.Write(arr[i]);
        }
    }
}
