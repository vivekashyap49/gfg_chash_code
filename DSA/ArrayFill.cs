// Array fill
// https://www.geeksforgeeks.org/problems/vector-fill/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' ',
            StringSplitOptions.RemoveEmptyEntries), int.Parse);
        int k = int.Parse(Console.ReadLine());
        new Solution().fill(arr, k);
        Console.WriteLine(string.Join(" ", arr));
    }
}

class Solution
{
    public void fill(int[] arr, int k)
    {
        Array.Fill(arr, k);
    }
}
