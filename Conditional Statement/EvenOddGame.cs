// GFG Problem: Even Odd Game
// https://www.geeksforgeeks.org/problems/even-odd-game--153136/1
// Task: Players take turns picking one apple, you first. Print You for odd n and Friend for even n.
// Example 1: 9 -> You
// Example 2: 4 -> Friend
// Time Complexity: O(1) | Auxiliary Space: O(1) for fixed-width input.
// Standalone practice version; adapt to the actual GFG editor template if needed.

using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());

        if (n % 2 != 0)
        {
            Console.WriteLine("You");
        }
        else
        {
            Console.WriteLine("Friend");
        }
    }
}
