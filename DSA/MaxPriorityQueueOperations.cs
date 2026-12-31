// Max Priority Queue Operations
// Provisional: exact C# contract not confirmed.
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int p = 0;
        int q = int.Parse(input[p++]);
        MaxPriorityQueue pq = new MaxPriorityQueue();
        List<string> result = new List<string>();
        while (q-- > 0)
        {
            int op = int.Parse(input[p++]);
            switch (op)
            {
                case 1: pq.push(int.Parse(input[p++])); break;
                case 2: result.Add(pq.pop().ToString()); break;
                case 3: result.Add(pq.peek().ToString()); break;
                case 4: result.Add(pq.isEmpty() ? "true" : "false"); break;
                case 5: result.Add(pq.size().ToString()); break;
            }
        }
        Console.WriteLine(string.Join(" ", result));
    }
}

class MaxPriorityQueue
{
    private PriorityQueue<int, long> pq = new PriorityQueue<int, long>();

    public void push(int x) { pq.Enqueue(x, -(long)x); }
    public int pop() { return pq.Count == 0 ? -1 : pq.Dequeue(); }
    public int peek() { return pq.Count == 0 ? -1 : pq.Peek(); }
    public bool isEmpty() { return pq.Count == 0; }
    public int size() { return pq.Count; }
}
