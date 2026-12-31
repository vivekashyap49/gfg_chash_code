// Regular Expression
// Provisional: exact C# problem contract unverified.
using System;
using System.Text.RegularExpressions;

class GFG
{
    static void Main(string[] args)
    {
        string text = Console.ReadLine();
        string pattern = Console.ReadLine();
        bool result = Regex.IsMatch(text, pattern);
        Console.WriteLine(result ? "true" : "false");
    }
}
