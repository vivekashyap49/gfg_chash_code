// BigInteger Multiply
// https://www.geeksforgeeks.org/problems/biginteger-multiply/1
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
        Console.WriteLine(new Solution().mul(x, y));
    }
}

class Solution
{
    public BigInteger mul(BigInteger x, BigInteger y)
    {
        return x * y;
    }
}
