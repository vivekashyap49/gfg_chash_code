// GFG Problem: Find if +ve, -ve or 0
// https://www.geeksforgeeks.org/problems/find-if-ve-ve-or-0--141631/1
// Task: Print Positive, Negative or Zero according to the sign of n, without adding a newline.
// Example 1: 5 -> Positive
// Example 2: -3 -> Negative
// Time Complexity: O(1) | Auxiliary Space: O(1) for fixed-width input.
// Standalone practice version; adapt to the actual GFG editor template if needed.

using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        if (n > 0)
        {
            Console.Write("Positive");
        }
        else if (n < 0)
        {
            Console.Write("Negative");
        }
        else
        {
            Console.Write("Zero");
        }
    }
}
