// Convert String to Lower Case
// https://www.geeksforgeeks.org/problems/convert-string-to-lowercase/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine();
        Console.WriteLine(new Solution().toLower(s));
    }
}

class Solution
{
    public string toLower(string s)
    {
        return s.ToLowerInvariant();
    }
}
