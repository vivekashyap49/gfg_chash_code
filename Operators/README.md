# Operators — GFG C#

All 11 titles in the supplied Operators screenshot, in order. Each file is a standalone beginner-friendly C# console solution. Run one file at a time, for example `dotnet run --file Operators/APTerm.cs`. Input is whitespace separated; for interactive terminal use, send EOF after entering input (Ctrl+Z then Enter on Windows, Ctrl+D on Unix).

| Problem | Solution | Requirement | Sample input | Expected output |
|---|---|---|---|---|
| [Arithmetic Operators](https://www.geeksforgeeks.org/problems/arithmetic-operators/1) | [ArithmeticOperators.cs](ArithmeticOperators.cs) | Print sum, difference, product, floating quotient (3 decimals), integer quotient and remainder. | `1 2` | `3 -1 2 0.500 0 1` |
| [Logical Operators](https://www.geeksforgeeks.org/problems/logical-operators-1605596247--132814/1) | [LogicalOperators.cs](LogicalOperators.cs) | Compute AND, OR, NOT of x, NOT of y; print lowercase Boolean values. | `true false` | `false true false true` |
| [Bitwise Operators](https://www.geeksforgeeks.org/problems/bitwise-operators-1597314674--135255/1) | [BitwiseOperators.cs](BitwiseOperators.cs) | Compute a XOR a, c XOR b, a AND b, and bitwise NOT of c XOR b. | `1 2 3` | `0 1 0 -2` |
| [Bitwise Shift Operators](https://www.geeksforgeeks.org/problems/bitwise-right-shift/1) | [BitwiseShiftOperators.cs](BitwiseShiftOperators.cs) | Print a shifted right by b positions, then a shifted left by b positions. | `5 2` | `1 20` |
| [Compare Two Numbers](https://www.geeksforgeeks.org/problems/compare-two-numbers/1) | [CompareTwoNumbers.cs](CompareTwoNumbers.cs) | Print 1 if a is strictly greater than b; otherwise print 0. | `4 6` | `0` |
| [Type Cast And Double It](https://www.geeksforgeeks.org/problems/typecast-and-double-it--153103/1) | [TypeCastAndDoubleIt.cs](TypeCastAndDoubleIt.cs) | Convert a digit string to an integer and print twice its value. | `5` | `10` |
| [Last Digit of Number](https://www.geeksforgeeks.org/problems/last-digit-of-a-number--145429/1) | [LastDigitOfNumber.cs](LastDigitOfNumber.cs) | Print the final decimal digit of the integer, ignoring its sign. | `10` | `0` |
| [AP Term](https://www.geeksforgeeks.org/problems/ap-term--150919/1) | [APTerm.cs](APTerm.cs) | Find the nth term of an arithmetic progression using a + (n - 1) * d. | `5 2 5` | `13` |
| [Swap Two Numbers](https://www.geeksforgeeks.org/problems/swap-the-numbers/1) | [SwapTwoNumbers.cs](SwapTwoNumbers.cs) | Exchange a and b and print the updated values. | `1 2` | `2 1` |
| [Evaluate Formulae](https://www.geeksforgeeks.org/problems/evaluate-formulae--133849/1) | [EvaluateFormulae.cs](EvaluateFormulae.cs) | Evaluate (a + b) / c + d using integer division in one expression. | `10 4 7 9` | `11` |
| [Concatenate Integers](https://www.geeksforgeeks.org/problems/concatenate-integers/1) | [ConcatenateIntegers.cs](ConcatenateIntegers.cs) | Join the decimal representations of a and b, rather than adding them. | `5 6` | `56` |

## Verification notes

The GFG Explore page and live C# editor templates were not directly available. Requirements and examples were recovered from public GFG problem mirrors, including recent snapshots. These are independently written C# implementations, not claimed as accepted GFG submissions.

- Arithmetic Operators: the newer [six-operation variant](https://www.geeksforgeeks.org/problems/arithmetic-operators/1) includes floating division to three decimal places. The older [five-operation variant](https://www.geeksforgeeks.org/problems/arithmetic-operators-1605594922/1) omits it. This file defaults to the six-operation variant; the comment explains the change for the older template. The exact variant assigned to the C# track remains unconfirmed.
- Type Cast And Double It uses BigInteger because a mirrored constraint allows very long digit strings. This avoids integer overflow, although the live judge's expected type is unverified.
- Swap Two Numbers is the previously audited matching title, now implemented in its correct folder.
- The test workflow checks two examples per file and extra cases for equality, last digits, and large integer input. Tests are local .NET tests, not hidden GFG judge tests.
