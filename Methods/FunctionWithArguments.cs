// Function With Arguments
// https://www.geeksforgeeks.org/problems/function-with-arguments-1605762259/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);
        Console.WriteLine(new Solution().argumentFunction(a, b));
    }
}

class Solution
{
    public int argumentFunction(int a, int b)
    {
        return a + b;
    }
}
