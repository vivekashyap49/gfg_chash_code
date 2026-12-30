// GFG Problem: Print With Separator
// https://www.geeksforgeeks.org/problems/print-with-separator/1
// Task: Print two strings with the given single-character separator between them.
// Example: Hello, World, @ -> Hello@World
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;

class GFG
{
    static void Main(string[] args)
    {
        // Read the two strings and separator, regardless of line breaks.
        string input = Console.In.ReadToEnd();
        string[] values = input.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        string a = values[0];
        string b = values[1];
        string separator = values[2];

        Console.WriteLine(a + separator + b);
    }
}
