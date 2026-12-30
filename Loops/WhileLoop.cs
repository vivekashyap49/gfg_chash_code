// While Loop
// https://www.geeksforgeeks.org/problems/while-loop/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        int i = 0;
        while (i <= n)
        {
            if (i > 0) Console.Write(" ");
            Console.Write(i);
            i++;
        }
    }
}
