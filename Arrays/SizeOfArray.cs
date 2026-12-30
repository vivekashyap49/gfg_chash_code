// Size of Array
// Provisional: exact GFG statement not retrieved.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(input, int.Parse);
        Console.WriteLine(new Solution().getSize(arr));
    }
}

class Solution
{
    public int getSize(int[] arr)
    {
        return arr.Length;
    }
}
