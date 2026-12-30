// GFG Problem: Taking Input
// https://www.geeksforgeeks.org/problems/taking-input/1
// Task:
// 1. Read a full string line and print it.
// 2. Read an integer and print it unchanged.
// 3. Read a floating-point number, print its floor as an integer.
// Example: Hello / 20 / 5.5 -> Hello / 20 / 5
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;
using System.Globalization;

class GFG
{
    static void Main(string[] args)
    {
        // Read the string as a complete line because it may contain spaces.
        string text = Console.ReadLine();

        int number = int.Parse(Console.ReadLine());

        // Use invariant culture so decimal input such as 5.5 is parsed consistently.
        double value = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        int floorValue = (int)Math.Floor(value);

        Console.WriteLine(text);
        Console.WriteLine(number);
        Console.WriteLine(floorValue);
    }
}
