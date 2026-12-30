// GFG Problem: Vowel or Not
// https://www.geeksforgeeks.org/problems/vowel-or-not0831/1
// Task: For an English letter, print lowercase true if it is a vowel, otherwise false.
// Example 1: a -> true
// Example 2: Z -> false
// Time Complexity: O(1) | Auxiliary Space: O(1) for fixed-width input.
// Standalone practice version; adapt to the actual GFG editor template if needed.

using System;

class GFG
{
    static void Main(string[] args)
    {
        char ch = char.ToLowerInvariant(char.Parse(Console.ReadLine().Trim()));
        if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
        {
            Console.WriteLine("true");
        }
        else
        {
            Console.WriteLine("false");
        }
    }
}
