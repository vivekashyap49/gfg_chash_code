// GFG Problem: The FizzBuzz Program
// https://www.geeksforgeeks.org/problems/the-fizzbuzz-program--125723/1
// Task: Print FizzBuzz for multiples of both 3 and 5, Fizz for 3, Buzz for 5, otherwise n.
// Example 1: 3 -> Fizz
// Example 2: 5 -> Buzz
// Time Complexity: O(1) | Auxiliary Space: O(1) for fixed-width input.
// Standalone practice version; adapt to the actual GFG editor template if needed.

using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());

        if (n % 3 == 0 && n % 5 == 0)
        {
            Console.WriteLine("FizzBuzz");
        }
        else if (n % 3 == 0)
        {
            Console.WriteLine("Fizz");
        }
        else if (n % 5 == 0)
        {
            Console.WriteLine("Buzz");
        }
        else
        {
            Console.WriteLine(n);
        }
    }
}
