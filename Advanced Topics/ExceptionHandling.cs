// Exception Handling
// Provisional: exact C# problem contract unverified.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);
        Console.WriteLine(new Solution().findMin(a, b));
    }
}

class Solution
{
    public int findMin(int a, int b)
    {
        int min = Math.Min(a + b, Math.Min(a - b, a * b));

        try
        {
            int q = a / b;
            if (a % b != 0 && ((a < 0) != (b < 0)))
                q--;
            min = Math.Min(min, q);
        }
        catch (DivideByZeroException)
        {
        }

        return min;
    }
}
