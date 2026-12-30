// Matrix Traversal
// https://www.geeksforgeeks.org/problems/2d-world-1614085379/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        int[][] mat = new int[n][];
        for (int i = 0; i < n; i++)
        {
            string[] row = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            mat[i] = Array.ConvertAll(row, int.Parse);
        }
        new Solution().twoDimensional(mat);
    }
}

class Solution
{
    public void twoDimensional(int[][] mat)
    {
        for (int i = 0; i < mat.Length; i++)
        {
            for (int j = 0; j < mat[i].Length; j++)
            {
                if (j > 0) Console.Write(" ");
                Console.Write(mat[i][j]);
            }
            Console.WriteLine();
        }
    }
}
