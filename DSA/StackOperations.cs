// Stack Operations
// https://www.geeksforgeeks.org/problems/stacks-operations/1
using System;
using System.Collections.Generic;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int p = 0;
        int t = int.Parse(input[p++]);
        while (t-- > 0)
        {
            int q = int.Parse(input[p++]);
            Stack<int> stack = new Stack<int>();
            List<string> result = new List<string>();
            while (q-- > 0)
            {
                string op = input[p++];
                switch (op)
                {
                    case "i": stack.Push(int.Parse(input[p++])); break;
                    case "r": if (stack.Count > 0) stack.Pop(); break;
                    case "h": result.Add(stack.Count == 0 ? "-1" : stack.Peek().ToString()); break;
                    case "f": result.Add(stack.Contains(int.Parse(input[p++])) ? "Yes" : "No"); break;
                }
            }
            Console.WriteLine(string.Join(" ", result));
        }
    }
}
