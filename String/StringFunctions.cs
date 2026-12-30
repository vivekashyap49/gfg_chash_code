// String Functions
// https://www.geeksforgeeks.org/problems/string-functions-i/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string s1 = Console.ReadLine();
        string s2 = Console.ReadLine();
        Solution obj = new Solution();
        Console.WriteLine(obj.trim(s1));
        Console.WriteLine(obj.exists(s1, s2));
        Console.WriteLine(obj.titleIt(s1));
        Console.WriteLine(obj.casesSwap(s1));
    }
}

class Solution
{
    public string trim(string s1)
    {
        return s1.Trim();
    }

    public int exists(string s1, string s2)
    {
        return s1.IndexOf(s2, StringComparison.Ordinal);
    }

    public string titleIt(string s1)
    {
        char[] arr = s1.ToCharArray();
        for (int i = 0; i < arr.Length; i++)
        {
            if (i == 0 || char.IsWhiteSpace(arr[i - 1]))
                arr[i] = char.ToUpperInvariant(arr[i]);
        }
        return new string(arr);
    }

    public string casesSwap(string s1)
    {
        char[] arr = s1.ToCharArray();
        for (int i = 0; i < arr.Length; i++)
        {
            if (char.IsUpper(arr[i]))
                arr[i] = char.ToLowerInvariant(arr[i]);
            else
                arr[i] = char.ToUpperInvariant(arr[i]);
        }
        return new string(arr);
    }
}
