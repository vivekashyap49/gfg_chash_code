// Queue Operations
// https://www.geeksforgeeks.org/problems/queue-operations/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int p = 0;
        int n = int.Parse(input[p++]);
        Queue<int> q = new Queue<int>();
        Solution obj = new Solution();
        for (int i = 0; i < n; i++)
            obj.insert(q, int.Parse(input[p++]));
        int m = int.Parse(input[p++]);
        for (int i = 0; i < m; i++)
            Console.WriteLine(obj.findFrequency(q, int.Parse(input[p++])));
    }
}

class Solution
{
    public void insert(Queue<int> q, int k)
    {
        q.Enqueue(k);
    }

    public int findFrequency(Queue<int> q, int k)
    {
        int count = 0;
        foreach (int x in q)
            if (x == k) count++;
        return count == 0 ? -1 : count;
    }
}
