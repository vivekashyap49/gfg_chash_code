// GFG Problem: Scientific Format
// https://www.geeksforgeeks.org/problems/scientific-format--141631/1
// Task: Read a double value and print it in scientific notation
// with exactly 4 digits after the decimal point.
// Example: 5.43 -> 5.4300e+00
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

        // The custom format keeps a lowercase e and a two-digit exponent.
        string result = number.ToString(
            "0.0000e+00",
            CultureInfo.InvariantCulture
        );

        Console.WriteLine(result);
    }
}
