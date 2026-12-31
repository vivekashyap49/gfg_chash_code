# DSA

| Problem | Solution | Requirement / basis |
|---|---|---|
| [Stack Operations](https://www.geeksforgeeks.org/problems/stacks-operations/1) | [StackOperations.cs](StackOperations.cs) | Insert, remove, inspect top and search; i/r/h/f queries. |
| [Queue Operations](https://www.geeksforgeeks.org/problems/queue-operations/1) | [QueueOperations.cs](QueueOperations.cs) | Insert values and find frequencies; absent values return -1. |
| [Queue Traversal](https://www.geeksforgeeks.org/problems/queue-traversal-1594111322/1) | [QueueTraversal.cs](QueueTraversal.cs) | Traverse queue in FIFO order and return its elements. |
| [Deque Operations](https://www.geeksforgeeks.org/problems/deque-implementations/1) | [DequeOperations.cs](DequeOperations.cs) | MyDeque: numeric queries 1–8 for both ends, emptiness and size. |
| [Deque Traversal](https://www.geeksforgeeks.org/problems/dequeue-traversal/1) | [DequeTraversal.cs](DequeTraversal.cs) | Print deque front to back. |
| [Array to Deque](https://www.geeksforgeeks.org/problems/insertion-in-deque/1) | [ArrayToDeque.cs](ArrayToDeque.cs) | Insert all array values into a deque in order. |
| [Min Priority Queue Operations](https://www.geeksforgeeks.org/problems/operations-on-priorityqueue/1) | [MinPriorityQueueOperations.cs](MinPriorityQueueOperations.cs) | Numeric queries: push, pop smallest, peek, empty and size. |
| Max Priority Queue Operations | [MaxPriorityQueueOperations.cs](MaxPriorityQueueOperations.cs) | Numeric queries: push, pop largest, peek, empty and size. **Provisional** |
| [Hash or Unordered Set Operations](https://www.geeksforgeeks.org/problems/c-stl-set-8-unordered-set/1) | [HashOrUnorderedSetOperations.cs](HashOrUnorderedSetOperations.cs) | HashSet queries a insert, b erase, c membership, d size (legacy variant). **Provisional** |
| [Hash Map or Dictionary Operations](https://www.geeksforgeeks.org/problems/c-stl-set-7-unordered-map/1) | [HashMapOrDictionaryOperations.cs](HashMapOrDictionaryOperations.cs) | Dictionary insert/update, lookup, count and removal (legacy analogue). **Provisional** |
| [Ordered or Tree Set Operations](https://www.geeksforgeeks.org/problems/c-stl-set-6-set/1) | [OrderedOrTreeSetOperations.cs](OrderedOrTreeSetOperations.cs) | SortedSet insert, traverse, remove, search and count (legacy analogue). **Provisional** |
| [Sort Array](https://www.geeksforgeeks.org/problems/sort-the-array0055/1) | [SortArray.cs](SortArray.cs) | Sort integers in ascending order. |
| [Array fill](https://www.geeksforgeeks.org/problems/vector-fill/1) | [ArrayFill.cs](ArrayFill.cs) | Replace every array element with k. |
| [Sort in Descending](https://www.geeksforgeeks.org/problems/sort-in-descending--141631/1) | [SortInDescending.cs](SortInDescending.cs) | Sort descending with a lambda comparator. |
| [Sort Strings Ignoring Case](https://www.geeksforgeeks.org/problems/comparator-sort-strings/1) | [SortStringsIgnoringCase.cs](SortStringsIgnoringCase.cs) | Sort strings lexicographically without changing case. |

Each program runs separately. For array programs enter elements on one line; Array Fill reads k on the next line. Queue Operations reads n, n values, m, and m queries. Stack and set/map operations read T then Q and query tokens per test. Deque and priority-queue operations read Q then numeric queries. These are local drivers, not verified GFG input formats. Use EOF after token input in an interactive terminal. Stack r removes without printing, matching the recovered example. Queue Traversal uses the return-array variant. Sort Strings Ignoring Case preserves original capitalization; order among case-insensitively equal strings is unspecified.

Four files are explicitly provisional: Max Priority Queue Operations assumes the min-queue query protocol with reversed priority; Hash or Unordered Set Operations uses the older unordered-set specification linked by a public catalog; Hash Map or Dictionary Operations and Ordered or Tree Set Operations use analogous older STL exercises. Their exact C# track requirements are unverified. All 15 titles match the screenshot, but online judge signatures and acceptance are unverified. Tests are local .NET examples only.

Audit update: a publicly indexed late-November 2026 GFG archive excerpt names the class `MaxPriorityQueue` and describes push/pop-largest operations. The class name now follows that evidence. The full C# method signatures, query codes and sample cases are still unavailable; this problem remains provisional. Both priority queues also have duplicate-element and empty-queue regression checks.
