// Ordered or Tree Set Operations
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
        int t = int.Parse(input[p++]);
        while (t-- > 0)
        {
            int q = int.Parse(input[p++]);
            SortedSet<int> set = new SortedSet<int>();
            List<int> result = new List<int>();
            while (q-- > 0)
            {
                switch (input[p++])
                {
                    case "a": set.Add(int.Parse(input[p++])); break;
                    case "b": result.AddRange(set); break;
                    case "c": set.Remove(int.Parse(input[p++])); break;
                    case "d": result.Add(set.Contains(int.Parse(input[p++])) ? 1 : -1); break;
                    case "e": result.Add(set.Count); break;
                }
            }
            Console.WriteLine(string.Join(" ", result));
        }
    }
}
