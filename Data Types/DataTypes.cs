// GFG Problem: Data Types
// https://www.geeksforgeeks.org/problems/data-types/1
// Task: Declare four variables named a, b, c and d with the required data types.
// C++ long long is represented by C# long (a 64-bit signed integer).
// Input: No input is required.
// Output: Verified
// Time Complexity: O(1) | Auxiliary Space: O(1)

using System;

class GFG
{
    static void Main(string[] args)
    {
        int a = 0;
        float b = 0.0f;
        double c = 0.0;
        long d = 0L;

        // Use all four variables and confirm their declarations.
        if (a == 0 && b == 0.0f && c == 0.0 && d == 0L)
        {
            Console.WriteLine("Verified");
        }
    }
}
