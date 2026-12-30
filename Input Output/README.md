# Input Output — GFG C#

This folder contains the 9 problems shown under **Input Output** in the supplied GFG C# Explore screenshots.

| # | GFG problem | C# file | Main requirement |
|---:|---|---|---|
| 1 | [Start Coding](https://www.geeksforgeeks.org/problems/start-coding-1/1) | [StartCoding.cs](StartCoding.cs) | Print `Hello World`. |
| 2 | [Learn to Comment](https://www.geeksforgeeks.org/problems/learn-to-comment/1) | [LearnToComment.cs](LearnToComment.cs) | Print the first and third values; comment out the second print. |
| 3 | [Print With Space](https://www.geeksforgeeks.org/problems/print-with-space/1) | [PrintWithSpace.cs](PrintWithSpace.cs) | Print two strings separated by one space. |
| 4 | [Print with Quotes](https://www.geeksforgeeks.org/problems/print-geeksforgeeks-with-quotes--141631/1) | [PrintWithQuotes.cs](PrintWithQuotes.cs) | Print `"GeeksForGeeks"`, including the quotes. |
| 5 | [Print With Separator](https://www.geeksforgeeks.org/problems/print-with-separator/1) | [PrintWithSeparator.cs](PrintWithSeparator.cs) | Print two strings with the supplied separator. |
| 6 | [Print with New Line](https://www.geeksforgeeks.org/problems/the-new-line/1) | [PrintWithNewLine.cs](PrintWithNewLine.cs) | Print `Geeks`, `for`, and `Geeks` on separate lines. |
| 7 | [Taking Input](https://www.geeksforgeeks.org/problems/taking-input/1) | [TakingInput.cs](TakingInput.cs) | Read a full string, an integer and a float; print the float's floor. |
| 8 | [Input Line](https://www.geeksforgeeks.org/problems/input-a-line/1) | [InputLine.cs](InputLine.cs) | Read and print a complete line containing spaces. |
| 9 | [Input Boolean Value](https://www.geeksforgeeks.org/problems/input-boolean-value/1) | [InputBooleanValue.cs](InputBooleanValue.cs) | Print 1 for true and 0 for false. |

## Code style

- Each `.cs` file is an independent console program.
- Uses a simple `class GFG` and `static void Main(string[] args)`.
- Reads from standard input and writes only the required answer (no prompts).
- No LINQ or advanced syntax is needed.
- For token-based questions, input tokens are split on whitespace. For line-based questions, `Console.ReadLine()` preserves spaces inside the line.

## Sample checks

| Problem | Sample input | Expected output |
|---|---|---|
| Start Coding | No input | `Hello World` |
| Learn to Comment | `5 6 15` | `5\n15` |
| Print With Space | `Hello World` | `Hello World` |
| Print with Quotes | No input | `"GeeksForGeeks"` |
| Print With Separator | `Hello World @` | `Hello@World` |
| Print with New Line | No input | `Geeks\nfor\nGeeks` |
| Taking Input | `Hello World\n20\n5.5` | `Hello World\n20\n5` |
| Input Line | `hello world` | `hello world` |
| Input Boolean Value | `true` | `1` |

Run one file at a time from the repository root:

```sh
dotnet run --file "Input Output/StartCoding.cs"
```

The GitHub Actions workflow compiles each standalone C# file and runs these sample checks whenever a commit is pushed. These are local console implementations of the problem requirements; the original GFG judge's C# editor template may differ, so submit only after matching its displayed template if it asks for a method-only body.
