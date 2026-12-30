// Concatenate and Reverse
// https://www.geeksforgeeks.org/problems/java-strings-set-15112/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string s1 = Console.ReadLine();
        string s2 = Console.ReadLine();
        Console.WriteLine(new Solution().concatReverse(s1, s2));
    }
}

class Solution
{
    public string concatReverse(string s1, string s2)
    {
        char[] arr = (s1 + s2).ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }
}
