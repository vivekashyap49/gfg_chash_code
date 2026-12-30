// Sum of Array
// https://www.geeksforgeeks.org/problems/sum-all-array-elements/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(input, int.Parse);
        Console.WriteLine(new Solution().arraySum(arr));
    }
}

class Solution
{
    public int arraySum(int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
        }
        return sum;
    }
}
