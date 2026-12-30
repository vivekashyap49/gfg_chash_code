// GFG Problem: Check Status
// https://www.geeksforgeeks.org/problems/check-the-status/1
// Task: Return true when exactly one number is non-negative and flag is 0, or both are negative and flag is 1.
// Example 1: 1 -1 0 -> true
// Example 2: -182 -9121 1 -> true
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
        int flag = int.Parse(values[2]);

        Solution solution = new Solution();
        bool result = solution.checkStatus(a, b, flag);
        Console.WriteLine(result.ToString().ToLowerInvariant());
    }
}

// Function-style solution; the console driver above is for local practice.
class Solution
{
    public bool checkStatus(int a, int b, int flag)
    {
        if (flag == 0)
        {
            return (a >= 0 && b < 0) || (a < 0 && b >= 0);
        }
        else if (flag == 1)
        {
            return a < 0 && b < 0;
        }
        return false;
    }
}
