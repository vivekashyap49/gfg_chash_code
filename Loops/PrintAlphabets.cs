// Print Alphabets
// https://www.geeksforgeeks.org/problems/print-alphabets--141628/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        char c1 = char.Parse(input[0]);
        char c2 = char.Parse(input[1]);
        for (char ch = c1; ch <= c2; ch++)
        {
            Console.Write(ch + " ");
        }
    }
}
