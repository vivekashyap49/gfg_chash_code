// For-Each Loop
// https://www.geeksforgeeks.org/problems/for-each-loop/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(input, int.Parse);
        new Solution().printElements(arr);
    }
}

class Solution
{
    public void printElements(int[] arr)
    {
        foreach (int x in arr)
        {
            Console.WriteLine(x);
        }
    }
}
