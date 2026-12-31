// Deque Operations
// https://www.geeksforgeeks.org/problems/deque-implementations/1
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
        MyDeque dq = new MyDeque();
        List<string> result = new List<string>();
        while (q-- > 0)
        {
            int op = int.Parse(input[p++]);
            switch (op)
            {
                case 1: dq.addFront(int.Parse(input[p++])); break;
                case 2: dq.addBack(int.Parse(input[p++])); break;
                case 3: result.Add(dq.removeFront().ToString()); break;
                case 4: result.Add(dq.removeBack().ToString()); break;
                case 5: result.Add(dq.elementAtFront().ToString()); break;
                case 6: result.Add(dq.elementAtBack().ToString()); break;
                case 7: result.Add(dq.isEmpty() ? "true" : "false"); break;
                case 8: result.Add(dq.size().ToString()); break;
            }
        }
        Console.WriteLine(string.Join(" ", result));
    }
}

class MyDeque
{
    private LinkedList<int> dq = new LinkedList<int>();

    public void addFront(int x) { dq.AddFirst(x); }
    public void addBack(int x) { dq.AddLast(x); }

    public int removeFront()
    {
        if (dq.Count == 0) return -1;
        int x = dq.First.Value;
        dq.RemoveFirst();
        return x;
    }

    public int removeBack()
    {
        if (dq.Count == 0) return -1;
        int x = dq.Last.Value;
        dq.RemoveLast();
        return x;
    }

    public int elementAtFront() { return dq.Count == 0 ? -1 : dq.First.Value; }
    public int elementAtBack() { return dq.Count == 0 ? -1 : dq.Last.Value; }
    public bool isEmpty() { return dq.Count == 0; }
    public int size() { return dq.Count; }
}
