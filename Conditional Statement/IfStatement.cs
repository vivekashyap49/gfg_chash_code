// GFG Problem: If Statement
// https://www.geeksforgeeks.org/problems/the-if-statement--113256/1
// Task: Print Big on its own line only when n > 100; always print Number.
// Example 1: 10 -> Number
// Example 2: 101 -> Big\nNumber
// Time Complexity: O(1) | Auxiliary Space: O(1) for fixed-width input.
// Standalone practice version; adapt to the actual GFG editor template if needed.

using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        if (n > 100)
        {
            Console.WriteLine("Big");
        }
        Console.WriteLine("Number");
    }
}
