# Loops

| Problem | Solution | Task | Time |
|---|---|---|---|
| [While Loop](https://www.geeksforgeeks.org/problems/while-loop/1) | [WhileLoop.cs](WhileLoop.cs) | Print 0 to n in increasing order using while. | O(n) |
| [For Loop](https://www.geeksforgeeks.org/problems/java-loops-set-11726/1) | [ForLoop.cs](ForLoop.cs) | Print the first n positive even numbers using for. | O(n) |
| [For-Each Loop](https://www.geeksforgeeks.org/problems/for-each-loop/1) | [ForEachLoop.cs](ForEachLoop.cs) | Print each integer of an array on its own line using foreach. | O(n) |
| [Break and Continue](https://www.geeksforgeeks.org/problems/print-numbers-with-specific-conditions/1) | [BreakAndContinue.cs](BreakAndContinue.cs) | From 1 to n skip multiples of 3 and stop at a multiple of 7. | O(min(n, 7)) |
| [Print GFG n times](https://www.geeksforgeeks.org/problems/print-gfg-n-times/1) | [PrintGFGNTimes.cs](PrintGFGNTimes.cs) | Print GFG exactly n times separated by spaces. | O(n) |
| [Binary to Decimal](https://www.geeksforgeeks.org/problems/binary-number-to-decimal-number3525/1) | [BinaryToDecimal.cs](BinaryToDecimal.cs) | Convert a binary string to its decimal integer. | O(n) |
| [Print Alphabets](https://www.geeksforgeeks.org/problems/print-alphabets--141628/1) | [PrintAlphabets.cs](PrintAlphabets.cs) | Print letters c1 through c2 with a space after each, no newline. | O(c2 - c1 + 1) |
| [Multiplication Table](https://www.geeksforgeeks.org/problems/print-table0303/1) | [MultiplicationTable.cs](MultiplicationTable.cs) | Return the first ten multiples of n as a list. | O(1) (10 values) |

Run one file at a time, e.g. `dotnet run --file Loops/ForLoop.cs`. For-Each Loop accepts the array elements in a single line; Print Alphabets accepts two whitespace-separated characters (send EOF for interactive input). Method-based problems include a small console driver for practice.

The requirements were matched from public GFG problem mirrors. The latest For-Each Loop mirrors use integers, unlike older string-array versions. While Loop uses the newer increasing-order version. Exact C# judge templates and judge acceptance remain unverified. All examples and boundary checks are in GitHub Actions.
