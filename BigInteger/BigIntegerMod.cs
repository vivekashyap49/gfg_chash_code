// BigInteger Mod
// https://www.geeksforgeeks.org/problems/biginteger-mod/1
using System;
using System.Numerics;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        BigInteger x = BigInteger.Parse(input[0]);
        BigInteger y = BigInteger.Parse(input[1]);
        Console.WriteLine(new Solution().mod(x, y));
    }
}

class Solution
{
    public BigInteger mod(BigInteger x, BigInteger y)
    {
        return y % x;
    }
}
