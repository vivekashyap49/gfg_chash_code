// Array to Deque
// https://www.geeksforgeeks.org/problems/insertion-in-deque/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' ',
            StringSplitOptions.RemoveEmptyEntries), int.Parse);
        Console.WriteLine(string.Join(" ", new Solution().dequeInit(arr)));
    }
}

class Solution
{
    public LinkedList<int> dequeInit(int[] arr)
    {
        LinkedList<int> dq = new LinkedList<int>();
        foreach (int x in arr)
            dq.AddLast(x);
        return dq;
    }
}
