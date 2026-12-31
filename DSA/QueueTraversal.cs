// Queue Traversal
// https://www.geeksforgeeks.org/problems/queue-traversal-1594111322/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' ',
            StringSplitOptions.RemoveEmptyEntries), int.Parse);
        Queue<int> q = new Queue<int>(arr);
        Console.WriteLine(string.Join(" ", new Solution().queueTraversal(q)));
    }
}

class Solution
{
    public int[] queueTraversal(Queue<int> q)
    {
        return q.ToArray();
    }
}
