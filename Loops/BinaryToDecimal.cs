// Binary to Decimal
// https://www.geeksforgeeks.org/problems/binary-number-to-decimal-number3525/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string b = Console.ReadLine();
        Console.WriteLine(new Solution().binaryToDecimal(b));
    }
}

class Solution
{
    public int binaryToDecimal(string b)
    {
        int result = 0;
        foreach (char ch in b)
        {
            result = result * 2 + (ch - '0');
        }
        return result;
    }
}
