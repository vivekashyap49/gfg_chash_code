// Deque Traversal
// https://www.geeksforgeeks.org/problems/dequeue-traversal/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' ',
            StringSplitOptions.RemoveEmptyEntries), int.Parse);
        LinkedList<int> dq = new LinkedList<int>(arr);
        new Solution().printDeque(dq);
    }
}

class Solution
{
    public void printDeque(LinkedList<int> dq)
    {
        Console.WriteLine(string.Join(" ", dq));
    }
}
