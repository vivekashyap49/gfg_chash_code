// Hash Map or Dictionary Operations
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
            Dictionary<int, int> map = new Dictionary<int, int>();
            List<int> result = new List<int>();
            while (q-- > 0)
            {
                switch (input[p++])
                {
                    case "a":
                        int key = int.Parse(input[p++]);
                        int value = int.Parse(input[p++]);
                        map[key] = value;
                        break;
                    case "b":
                        result.Add(map.TryGetValue(int.Parse(input[p++]), out int x) ? x : -1);
                        break;
                    case "c": result.Add(map.Count); break;
                    case "d": map.Remove(int.Parse(input[p++])); break;
                }
            }
            Console.WriteLine(string.Join(" ", result));
        }
    }
}
