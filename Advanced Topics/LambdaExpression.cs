// Lambda Expression
// https://www.geeksforgeeks.org/problems/lambda-expression-in-c/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        Func<int, int> square = x => x * x;
        Console.WriteLine(square(n));
    }
}
