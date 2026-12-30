// Substring
// https://www.geeksforgeeks.org/problems/substring/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine();
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int l = int.Parse(input[0]);
        int r = int.Parse(input[1]);
        Console.WriteLine(new Solution().substring(s, l, r));
    }
}

class Solution
{
    public string substring(string s, int l, int r)
    {
        return s.Substring(l, r - l + 1);
    }
}
