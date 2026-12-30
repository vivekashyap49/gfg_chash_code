# Arrays

| Problem | Solution | Task | Time |
|---|---|---|---|
| Size of Array (provisional) | [SizeOfArray.cs](SizeOfArray.cs) | Return number of array elements (provisional interpretation). | O(1) |
| [Array or List Traversal](https://www.geeksforgeeks.org/problems/array-traversal/1) | [ArrayOrListTraversal.cs](ArrayOrListTraversal.cs) | Print array elements in order, space-separated, no newline. | O(n) |
| [Sum of Array](https://www.geeksforgeeks.org/problems/sum-all-array-elements/1) | [SumOfArray.cs](SumOfArray.cs) | Return the sum of array elements. | O(n) |
| [Array End Insert](https://www.geeksforgeeks.org/problems/array-insert-at-end/1) | [ArrayEndInsert.cs](ArrayEndInsert.cs) | Append val to a list. | O(1) amortized |
| [Decrement Array Values by 1](https://www.geeksforgeeks.org/problems/decrement-array-values/1) | [DecrementArrayValuesBy1.cs](DecrementArrayValuesBy1.cs) | Subtract 1 from every element and return the array. | O(n) |
| [Array Reverse Traversal](https://www.geeksforgeeks.org/problems/array-traversal-reverse/1) | [ArrayReverseTraversal.cs](ArrayReverseTraversal.cs) | Print array in reverse order without modifying it. | O(n) |
| [Matrix Traversal](https://www.geeksforgeeks.org/problems/2d-world-1614085379/1) | [MatrixTraversal.cs](MatrixTraversal.cs) | Print a square matrix row by row, one line per row. | O(n^2) |

Run one file at a time, e.g. `dotnet run --file Arrays/SumOfArray.cs`. Enter array elements on one line. For Array End Insert, enter the value on the next line. For Matrix Traversal, enter n followed by n rows of n elements each.

Methods use O(1) auxiliary space excluding input and output; List.Add may resize its backing array. Console drivers are for local practice. Matrix Traversal uses jagged arrays in C#.

Six problem requirements were located from GFG or public problem mirrors. Size of Array is a provisional implementation of returning arr.Length: its exact problem URL, statement, and expected signature were not retrieved. No extra questions added. Live C# judge templates and online judge acceptance are not verified. CI tests the local programs.
