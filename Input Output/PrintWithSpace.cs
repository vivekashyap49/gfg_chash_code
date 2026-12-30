// GFG Problem: Print With Space
// https://www.geeksforgeeks.org/problems/print-with-space/1
// Task: Print two input strings on one line with exactly one space between them.
// Example: Hello, World -> Hello World
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;

class GFG
{
    static void Main(string[] args)
    {
        // Read tokens so the two strings may be separated by spaces or new lines.
        string input = Console.In.ReadToEnd();
        string[] values = input.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        string a = values[0];
        string b = values[1];

        Console.WriteLine(a + " " + b);
    }
}
