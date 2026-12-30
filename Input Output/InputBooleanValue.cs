// GFG Problem: Input Boolean Value
// https://www.geeksforgeeks.org/problems/input-boolean-value/1
// Task: Print 1 when the input is true and 0 when the input is false.
// Examples: true -> 1, false -> 0
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;

class GFG
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine();

        bool value = bool.Parse(input.Trim());

        Console.WriteLine(value ? 1 : 0);
    }
}
