# BigInteger

| Problem | C# file | Task |
|---|---|---|
| [BigInteger Multiply](https://www.geeksforgeeks.org/problems/biginteger-multiply/1) | [BigIntegerMultiply.cs](BigIntegerMultiply.cs) | Return x * y. |
| [Sum of Big Integers](https://www.geeksforgeeks.org/problems/sum-of-big-integers/1) | [SumOfBigIntegers.cs](SumOfBigIntegers.cs) | Return x + y. |
| [BigInteger Mod](https://www.geeksforgeeks.org/problems/biginteger-mod/1) | [BigIntegerMod.cs](BigIntegerMod.cs) | Return y % x, as required by the original examples. |
| [Factorials of Large](https://www.geeksforgeeks.org/problems/factorials-of-large-numbers2508/1) | [FactorialsOfLarge.cs](FactorialsOfLarge.cs) | Return the digits of n! as a list in decimal order. |

Use System.Numerics.BigInteger. Run files individually. For the first three problems, enter two positive integers separated by whitespace and send EOF in an interactive terminal. For factorial, enter n; the method returns a digit list, and the driver prints the digits together.

The original Mod examples establish operand order: x=3, y=4 gives 1; x=8, y=2 gives 2. Therefore the implementation uses y % x (x is positive under the stated constraints).

All four tasks were matched to public problem mirrors; the factorial title is shortened in the screenshot. The exact live C# editor signatures and GFG judge acceptance are not independently verified. Local tests include large integers, carry, exact divisibility and factorials beyond 64-bit range. BigInteger arithmetic and decimal conversion costs depend on operand length; factorial requires n-1 multiplications for n >= 1 and storage proportional to the digits of n!.
