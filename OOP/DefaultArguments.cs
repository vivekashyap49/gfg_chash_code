// Default Arguments
// Provisional: exact C# problem contract unavailable.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);
        Solution obj = new Solution();
        if (input.Length == 2)
            Console.WriteLine(obj.sum(a, b));
        else if (input.Length == 3)
            Console.WriteLine(obj.sum(a, b, int.Parse(input[2])));
        else
            Console.WriteLine(obj.sum(a, b, int.Parse(input[2]), int.Parse(input[3])));
    }
}

class Solution
{
    public int sum(int a, int b, int c = 0, int d = 0)
    {
        return a + b + c + d;
    }
}
