// Sum of Big Integers
// https://www.geeksforgeeks.org/problems/sum-of-big-integers/1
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
        Console.WriteLine(new Solution().add(x, y));
    }
}

class Solution
{
    public BigInteger add(BigInteger x, BigInteger y)
    {
        return x + y;
    }
}
