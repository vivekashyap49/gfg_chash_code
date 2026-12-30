// Slice String
// https://www.geeksforgeeks.org/problems/slice-the-string--141628/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine();
        Console.WriteLine(new Solution().sliceString(s));
    }
}

class Solution
{
    public string sliceString(string s)
    {
        if (s.Length <= 2)
            return "";
        return s.Substring(1, s.Length - 2);
    }
}
