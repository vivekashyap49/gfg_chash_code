# Data Types — GFG C#

This folder contains the exact four questions shown under **Data Types** in the supplied GFG C# Explore screenshot.

## Questions and solutions

| # | GFG problem | C# file | Task |
|---:|---|---|---|
| 1 | [Data Types](https://www.geeksforgeeks.org/problems/data-types/1) | [DataTypes.cs](DataTypes.cs) | Declare a, b, c, and d as int, float, double, and C# long respectively. |
| 2 | [Type Conversion](https://www.geeksforgeeks.org/problems/type-conversion--151956/1) | [TypeConversion.cs](TypeConversion.cs) | Convert a double to int using explicit casting. |
| 3 | [Learning to be Precise](https://www.geeksforgeeks.org/problems/learning-to-be-precise/1) | [LearningToBePrecise.cs](LearningToBePrecise.cs) | Print a / b rounded to exactly 3 decimal places. |
| 4 | [Scientific Format](https://www.geeksforgeeks.org/problems/scientific-format--141631/1) | [ScientificFormat.cs](ScientificFormat.cs) | Print a double in scientific notation with 4 digits after the decimal point. |

## Original problem requirements and examples

### 1. Data Types

Declare four variables named a, b, c, and d with types int, float, double, and long long respectively. The variables are checked in the main function.

C# does not have a long long keyword. C# long is a signed 64-bit integer and is the direct equivalent for this task.

- Input: None
- Output: Verified
- Time: O(1)
- Auxiliary space: O(1)

### 2. Type Conversion

Given a double value d, typecast it to an integer value and print it.

| Input | Output |
|---|---:|
| 10.23 | 10 |
| 19.1 | 19 |

The explicit cast (int)d truncates the fractional part; it does not round to the nearest integer.

- Time: O(1)
- Auxiliary space: O(1)

### 3. Learning to be Precise

Given two floating-point numbers a and b, print a / b rounded to exactly 3 decimal places. The current statement specifies one formatted result.

| Input | Output |
|---|---|
| 5.43 2.653 | 2.047 |
| 10.0 3.0 | 3.333 |

Constraints: 1 ≤ a, b ≤ 100.

- Time: O(1)
- Auxiliary space: O(1)

**GFG submission format:** This is a function-based problem. The solution preserves the GFG-style method precise(float a, float b) inside class Solution; it intentionally has no Main() method.

### 4. Scientific Format

Given a double value a, print it in scientific notation with exactly 4 digits after the decimal point.

| Input | Output |
|---|---|
| 5.43 | 5.4300e+00 |

Constraints: 1 ≤ a ≤ 100.

- Time: O(1)
- Auxiliary space: O(1)

The C# custom format 0.0000e+00 preserves the lowercase exponent marker and the two-digit exponent used in the sample. An additional upper-bound check uses input 100 and expects 1.0000e+02.

## Running the standalone programs

Run one file at a time from the repository root:

~~~sh
dotnet run --file "Data Types/DataTypes.cs"
dotnet run --file "Data Types/TypeConversion.cs"
dotnet run --file "Data Types/ScientificFormat.cs"
~~~

LearningToBePrecise.cs is submitted as a GFG class/method solution, so it is tested using a small local driver in GitHub Actions rather than by adding a non-GFG Main() to the submission file.
