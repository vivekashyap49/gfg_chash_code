# Verification backlog

All 96 screenshot entries have a C# file. The following 20 are explicitly provisional and require the original GFG C# statement, examples and editor signature before they can be considered exact solutions.

| Folder | Provisional files |
|---|---|
| Arrays (1) | SizeOfArray.cs |
| OOP (11) | AddComplexNumbers.cs, EncapsulationInOOP.cs, StaticMethod.cs, InheritanceInOOP.cs, MethodOverriding.cs, AbstractionInOOPs.cs, MultilevelInheritanceInOOP.cs, MethodOverloading.cs, DefaultArguments.cs, SelfReferentialClass.cs, GenericClassImplementation.cs |
| Advanced Topics (4) | LambdaWithMultipleParameters.cs, ExceptionHandling.cs, GenericClassImplementation.cs, RegularExpression.cs |
| DSA (4) | MaxPriorityQueueOperations.cs, HashOrUnorderedSetOperations.cs, HashMapOrDictionaryOperations.cs, OrderedOrTreeSetOperations.cs |

## Additional checks

- Resolve the older vs newer Arithmetic Operators statement and any other ambiguous variants.
- Check exact live C# editor signatures for all 96 entries; local drivers are not necessarily judge submission templates.
- Confirm duplicate Generic Class Implementation uses the same contract in both topics.
- Baseline commit c534c56f99a615e9e6008a0eb16639a4a86e124a passed [CI run 52883542454](https://github.com/vivekashyap49/gfg_chash_code/actions/runs/52883542454). Local compilation and example checks do not establish hidden-test acceptance.
- No extra random questions are counted toward the 96 entries.


## Audit — 31 December 2026

Rechecked the official [C# Explore page](https://www.geeksforgeeks.org/explore/csharp-programming), candidate problem links, publicly indexed search results, and repository files. The Explore page was inaccessible to the available web reader. Individual older practice links returned only navigation rather than their problem statements. The live C# editor was not accessible. No provisional item was promoted to exact status without its full contract.

| File | Evidence / remaining issue |
|---|---|
| Arrays/SizeOfArray.cs | Array.Length is valid C#; exact exercise, input and method unknown. |
| OOP/AddComplexNumbers.cs | Component addition practice; original class fields and format unknown. |
| OOP/EncapsulationInOOP.cs | Java Person analogue; exact C# class contract unknown. |
| OOP/StaticMethod.cs | Python Addition analogue; exact C# method unknown. |
| OOP/InheritanceInOOP.cs | Java Employee analogue; exact C# members unknown. |
| OOP/MethodOverriding.cs | Python Employee analogue; exact C# return text and signature unknown. |
| OOP/AbstractionInOOPs.cs | Java Shape/Square analogue; exact C# abstract contract unknown. |
| OOP/MultilevelInheritanceInOOP.cs | Concept-only three-level inheritance example. |
| OOP/MethodOverloading.cs | Java Calculator analogue; exact C# overloads unknown. |
| OOP/DefaultArguments.cs | Optional-parameter sum example; required defaults and signature unknown. |
| OOP/SelfReferentialClass.cs | Concept-only linked Node example. |
| OOP/GenericClassImplementation.cs | Concept-only Box class. |
| Advanced Topics/LambdaWithMultipleParameters.cs | Concept-only two-argument addition lambda. |
| Advanced Topics/ExceptionHandling.cs | Newer mirrored minimum/floor-division variant conflicts with older maximum variant. |
| Advanced Topics/GenericClassImplementation.cs | Same code as OOP placement, apart from header comments; original duplicate contract unknown. |
| Advanced Topics/RegularExpression.cs | Concept-only regex matching example; exact matching rule unknown. |
| DSA/MaxPriorityQueueOperations.cs | Indexed late-November archive excerpt supports class MaxPriorityQueue and largest-element removal. Class capitalization corrected; full contract still unavailable. |
| DSA/HashOrUnorderedSetOperations.cs | Older unordered-set problem; current C# query format unknown. |
| DSA/HashMapOrDictionaryOperations.cs | Older unordered-map analogue; current C# query format unknown. |
| DSA/OrderedOrTreeSetOperations.cs | Older ordered-set analogue; current C# query format unknown. |

Also identified a newer indexed Stack Operations Question using MyStack, unlike the older i/r/h/f variant currently used in DSA/StackOperations.cs. It cannot yet be confirmed as the exact screenshot exercise; retain the current version and flag it for variant comparison.

To resolve the source blocker, capture the original problem statement, examples, constraints and C# starter template for each unresolved item. Titles alone are insufficient. No need to provide the existing topic-list screenshots again.
