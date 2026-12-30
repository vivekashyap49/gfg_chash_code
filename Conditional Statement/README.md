# Conditional Statement — GFG C#

The nine titles from the supplied GFG screenshot, in the same order.

| Problem | C# file | Requirement | Example input | Expected output |
|---|---|---|---|---|
| [If Statement](https://www.geeksforgeeks.org/problems/the-if-statement--113256/1) | [IfStatement.cs](IfStatement.cs) | Print Big on its own line only when n > 100; always print Number. | `10` | `Number` |
| [Vowel or Not](https://www.geeksforgeeks.org/problems/vowel-or-not0831/1) | [VowelOrNot.cs](VowelOrNot.cs) | For an English letter, print lowercase true if it is a vowel, otherwise false. | `a` | `true` |
| [Find if +ve, -ve or 0](https://www.geeksforgeeks.org/problems/find-if-ve-ve-or-0--141631/1) | [FindPositiveNegativeOrZero.cs](FindPositiveNegativeOrZero.cs) | Print Positive, Negative or Zero according to the sign of n, without adding a newline. | `5` | `Positive` |
| [Decision Making](https://www.geeksforgeeks.org/problems/decision-making/1) | [DecisionMaking.cs](DecisionMaking.cs) | Compare n and m; print less, equal or greater for n relative to m. | `4 8` | `less` |
| [Check Status](https://www.geeksforgeeks.org/problems/check-the-status/1) | [CheckStatus.cs](CheckStatus.cs) | Return true when exactly one number is non-negative and flag is 0, or both are negative and flag is 1. | `1 -1 0` | `true` |
| [Switch Statement](https://www.geeksforgeeks.org/problems/switch-statement/1) | [SwitchStatement.cs](SwitchStatement.cs) | Use switch to print the English name of integers 1 to 9; otherwise print Unknown. | `10` | `Unknown` |
| [Even Odd Game](https://www.geeksforgeeks.org/problems/even-odd-game--153136/1) | [EvenOddGame.cs](EvenOddGame.cs) | Players take turns picking one apple, you first. Print You for odd n and Friend for even n. | `9` | `You` |
| [The FizzBuzz Program](https://www.geeksforgeeks.org/problems/the-fizzbuzz-program--125723/1) | [TheFizzBuzzProgram.cs](TheFizzBuzzProgram.cs) | Print FizzBuzz for multiples of both 3 and 5, Fizz for 3, Buzz for 5, otherwise n. | `3` | `Fizz` |
| [Calculator](https://www.geeksforgeeks.org/problems/calculator--172632/1) | [Calculator.cs](Calculator.cs) | For operator 1 add, 2 subtract b from a, 3 multiply, otherwise print Invalid Input. | `1 2 3` | `2` |

Run individual files with `dotnet run --file "Conditional Statement/VowelOrNot.cs"`. For multiple input tokens, input can be separated by spaces or new lines; send EOF (Ctrl+Z then Enter on Windows, Ctrl+D on Unix) when using the interactive terminal.

## Verification and assumptions

- The requirements were recovered from public GFG problem mirrors because the live C# editor was unavailable. These are standalone C# implementations; the exact online judge signature is not verified.
- Vowel or Not prints lowercase true/false, not YES/NO as in the original provisional practice file.
- Check Status treats zero as non-negative. It includes a function-style implementation plus a console driver for local testing. If the live template uses a bool flag instead of int, adapt the parameter to the template.
- Decision Making compares n to m; the mirrored prose and accepted code agree on the rule despite an inconsistent copied example.
- If Statement prints Big and Number on separate lines for n > 100, consistent with the accepted mirror code.
- Calculator supports only operators 1, 2, 3; 4 is invalid (not division).
- The automated .NET workflow tests all nine programs with multiple examples and boundary cases. These checks are not GFG online judge acceptance.
