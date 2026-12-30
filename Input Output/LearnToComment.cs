// GFG Problem: Learn to Comment
// https://www.geeksforgeeks.org/problems/learn-to-comment/1
// Task: Read a, b and c. Print a and c; keep the line for b commented.
// Example: 5, 6, 15 -> 5 and 15 on separate lines.
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;

class GFG
{
    static void Main(string[] args)
    {
        // Read all three integers. This accepts values separated by spaces or new lines.
        string input = Console.In.ReadToEnd();
        string[] values = input.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        int a = int.Parse(values[0]);
        int b = int.Parse(values[1]);
        int c = int.Parse(values[2]);

        Console.WriteLine(a);

        // This line is intentionally commented as required by the problem.
        // Console.WriteLine(b);

        Console.WriteLine(c);
    }
}
