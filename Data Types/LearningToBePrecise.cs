// GFG Problem: Learning to be Precise
// https://www.geeksforgeeks.org/problems/learning-to-be-precise/1
// Task: Print a / b rounded to exactly 3 digits after the decimal point.
// Example 1: a = 5.43, b = 2.653 -> 2.047
// Example 2: a = 10.0, b = 3.0 -> 3.333
// GFG user-task method: precise(float a, float b)
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;
using System.Globalization;

class Solution
{
    public void precise(float a, float b)
    {
        float result = a / b;

        Console.WriteLine(
            result.ToString("F3", CultureInfo.InvariantCulture)
        );
    }
}
