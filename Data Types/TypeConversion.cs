// GFG Problem: Type Conversion
// https://www.geeksforgeeks.org/problems/type-conversion--151956/1
// Task: Read a double value, convert it to int and print the integer value.
// Example 1: 10.23 -> 10
// Example 2: 19.1 -> 19
// Note: Explicit casting removes the fractional part; it does not round.
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;
using System.Globalization;

class GFG
{
    static void Main(string[] args)
    {
        double number = double.Parse(
            Console.ReadLine(),
            CultureInfo.InvariantCulture
        );

        int result = (int)number;

        Console.WriteLine(result);
    }
}
