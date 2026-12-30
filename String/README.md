# String

| Problem | Solution | Task |
|---|---|---|
| [Check Consonants and Vowels](https://www.geeksforgeeks.org/problems/consonants-and-vowels-check-java/1) | [CheckConsonantsAndVowels.cs](CheckConsonantsAndVowels.cs) | Compare vowel and consonant counts. |
| [String Functions](https://www.geeksforgeeks.org/problems/string-functions-i/1) | [StringFunctions.cs](StringFunctions.cs) | Trim, find first index, capitalize word initials, and swap case. |
| [Convert String to Lower Case](https://www.geeksforgeeks.org/problems/convert-string-to-lowercase/1) | [ConvertStringToLowerCase.cs](ConvertStringToLowerCase.cs) | Convert uppercase letters to lowercase. |
| [Substring](https://www.geeksforgeeks.org/problems/substring/1) | [Substring.cs](Substring.cs) | Return characters from l to r inclusive. |
| [Slice String](https://www.geeksforgeeks.org/problems/slice-the-string--141628/1) | [SliceString.cs](SliceString.cs) | Remove the first and last characters. |
| [Concatenate and Reverse](https://www.geeksforgeeks.org/problems/java-strings-set-15112/1) | [ConcatenateAndReverse.cs](ConcatenateAndReverse.cs) | Join two strings and reverse the result. |

Run each file separately. Enter strings on separate lines; for Substring enter the string, then l and r separated by whitespace (send EOF in an interactive terminal). String Functions preserves original spaces for operations other than trim and uses zero-based indexing. Methods use O(n) time and O(n) output/temporary space except the vowel comparison, which uses O(1) extra space, and substring/slice, whose cost depends on returned length. Searching uses .NET IndexOf (worst-case depends on pattern length). Requirements are based on public GFG problem mirrors; live C# judge signatures and acceptance are not verified. Local regression tests are included.
