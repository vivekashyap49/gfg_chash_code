// For Loop
// https://www.geeksforgeeks.org/problems/java-loops-set-11726/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i <= n; i++)
        {
            if (i > 1) Console.Write(" ");
            Console.Write(2 * i);
        }
    }
}
