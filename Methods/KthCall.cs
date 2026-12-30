// Kth Call
// https://www.geeksforgeeks.org/problems/kth-call--141631/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        Solution obj = new Solution();
        for (int i = 0; i < n; i++)
        {
            obj.utility();
        }
    }
}

class Solution
{
    private int count = 0;

    public void utility()
    {
        if (count > 0) Console.Write(" ");
        count++;
        Console.Write(count);
    }
}
