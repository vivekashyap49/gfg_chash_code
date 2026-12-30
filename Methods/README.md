# Methods

| Problem | Solution | Task | Example |
|---|---|---|---|
| [Function With No Arguments](https://www.geeksforgeeks.org/problems/function-with-no-arguments-1605703188/1) | [FunctionWithNoArguments.cs](FunctionWithNoArguments.cs) | Print Hello from a method without parameters. | No input → Hello |
| [Function With Return](https://www.geeksforgeeks.org/problems/function-with-return-value/1) | [FunctionWithReturn.cs](FunctionWithReturn.cs) | Return twice n. | 2 → 4 |
| [Function With Arguments](https://www.geeksforgeeks.org/problems/function-with-arguments-1605762259/1) | [FunctionWithArguments.cs](FunctionWithArguments.cs) | Return the sum of two arguments. | 2 3 → 5 |
| [Kth Call](https://www.geeksforgeeks.org/problems/kth-call--141631/1) | [KthCall.cs](KthCall.cs) | Print the number of times utility has been called. | 4 → 1 2 3 4 |
| [Day Before n Days](https://www.geeksforgeeks.org/problems/days-before-n-days/1) | [DayBeforeNDays.cs](DayBeforeNDays.cs) | Return the weekday index n days before d (Sunday = 0). | 4 3 → 1 |
| [First Digit](https://www.geeksforgeeks.org/problems/first-digit-of-a-number/1) | [FirstDigit.cs](FirstDigit.cs) | Return the first decimal digit of n. | 123 → 1 |

Each file contains a short Solution class and a console driver for practice. For two-number inputs use whitespace separation and EOF. The requirements and method names are based on public GFG problem mirrors; the live C# judge signatures and online acceptance are not verified. First Digit is interpreted as First Digit of a Number, not the unrelated array-product problem. Each method uses constant auxiliary space; First Digit takes O(log n) time for positive n, and each of the other methods takes O(1) time per call (excluding driver input/output). Kth Call uses an instance counter and assumes the driver reuses one Solution object.
