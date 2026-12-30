// Decrement Array Values by 1
// https://www.geeksforgeeks.org/problems/decrement-array-values/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(input, int.Parse);
        Console.WriteLine(string.Join(" ", new Solution().decrementArray(arr, arr.Length)));
    }
}

class Solution
{
    public int[] decrementArray(int[] arr, int n)
    {
        for (int i = 0; i < n; i++)
        {
            arr[i]--;
        }
        return arr;
    }
}
