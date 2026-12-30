// Check Consonants and Vowels
// https://www.geeksforgeeks.org/problems/consonants-and-vowels-check-java/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine();
        new Solution().checkString(s);
    }
}

class Solution
{
    public void checkString(string s)
    {
        int vowels = 0;
        foreach (char ch in s)
        {
            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                vowels++;
        }

        int consonants = s.Length - vowels;
        if (vowels > consonants)
            Console.WriteLine("Yes");
        else if (vowels < consonants)
            Console.WriteLine("No");
        else
            Console.WriteLine("Same");
    }
}
