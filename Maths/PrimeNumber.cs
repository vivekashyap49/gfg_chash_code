// Prime Number
// GFG: https://www.geeksforgeeks.org/problems/prime-number2314/1
// Standalone practice version; exact C# Explore membership and judge signature unverified.
// Input/output: One integer. Print 1 if prime, otherwise 0.
// Example input: 49 (\n = new line)
// Example output: 0
// Time: O(sqrt(n)) for n >= 2; Auxiliary space: O(1).
using System;

class Program
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        bool isPrime = n >= 2;
        for (int i = 2; isPrime && i <= n / i; i++)
        {
            if (n % i == 0)
                isPrime = false;
        }
        Console.WriteLine(isPrime ? 1 : 0);
    }
}
