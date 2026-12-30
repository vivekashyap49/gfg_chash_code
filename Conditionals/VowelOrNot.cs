// Vowel or Not
// GFG: https://www.geeksforgeeks.org/problems/vowel-or-not0831/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: One English letter. Print YES if it is a vowel, otherwise NO.
// Example input: E (\n = new line)
// Example output: YES
// Time: O(1); Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        char ch = char.ToLowerInvariant(char.Parse(Console.ReadLine()));
        if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            Console.WriteLine("YES");
        else
            Console.WriteLine("NO");
    }
}
