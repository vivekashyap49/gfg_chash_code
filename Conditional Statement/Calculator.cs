// GFG Problem: Calculator
// https://www.geeksforgeeks.org/problems/calculator--172632/1
// Task: For operator 1 add, 2 subtract b from a, 3 multiply, otherwise print Invalid Input.
// Example 1: 1 2 3 -> 2
// Example 2: 2 2 2 -> 0
// Time Complexity: O(1) | Auxiliary Space: O(1) for fixed-width input.
// Standalone practice version; adapt to the actual GFG editor template if needed.

using System;

class GFG
{
    static void Main(string[] args)
    {
        // Accept input separated by spaces or new lines.
        string[] values = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        int a = int.Parse(values[0]);
        int b = int.Parse(values[1]);
        int optr = int.Parse(values[2]);

        switch (optr)
        {
            case 1: Console.WriteLine(a + b); break;
            case 2: Console.WriteLine(a - b); break;
            case 3: Console.WriteLine(a * b); break;
            default: Console.WriteLine("Invalid Input"); break;
        }
    }
}
