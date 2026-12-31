# GFG C# Problem Solving

Target: [GeeksforGeeks — C Sharp Programming](https://www.geeksforgeeks.org/explore/csharp-programming).

The supplied screenshots identify **96 exact problems across 12 topics**. Work is completed one topic folder at a time, in the same order as the GFG Explore page. No extra practice questions are included in the 96-question target.

## Topic-wise progress

| GFG topic | Problems | Status |
|---|---:|---|
| [Input Output](Input%20Output/README.md) | 9 | **9/9 added** |
| [Data Types](Data%20Types/README.md) | 4 | **4/4 added** |
| [Operators](Operators/README.md) | 11 | **11/11 added** |
| [Conditional Statement](Conditional%20Statement/README.md) | 9 | **9/9 added** |
| [Loops](Loops/README.md) | 8 | **8/8 added** |
| [Methods](Methods/README.md) | 6 | **6/6 added** |
| [Arrays](Arrays/README.md) | 7 | **7/7 added (1 provisional)** |
| [String](String/README.md) | 6 | **6/6 added** |
| [OOP](OOP/README.md) | 12 | **12/12 added (11 provisional)** |
| [Advanced Topics](Advanced%20Topics/README.md) | 5 | **5/5 added (4 provisional)** |
| [DSA](DSA/README.md) | 15 | **15/15 added (4 provisional)** |
| [BigInteger](BigInteger/README.md) | 4 | **4/4 added** |
| **Total** | **96** | **96/96 files added (20 explicitly provisional)** |

## Coding standard

- Beginner-friendly C# with clear variable names and minimal comments.
- One .cs file per exact GFG problem.
- Original GFG link, problem requirement, sample input/output, and complexity notes.
- Standard input/output only for complete-program questions; no unnecessary prompts.
- Preserve GFG class/method signatures for function-based questions.
- Compile and sample-test each completed topic folder before moving on.

## Provisional solution audit

The earlier 10 provisional solutions were compared against the exact 96-question screenshot list. Only **Swap Two Numbers** and **Vowel or Not** match. The other eight are outside the list and are excluded. Both matching problems have been recreated in their correct folders: Swap Two Numbers under Operators and Vowel or Not under Conditional Statement.

See [the full provisional audit](PROVISIONAL_AUDIT.md).

## Verification

GitHub Actions compiles each C# file separately and runs local sample checks. Most files include a console driver for practice; LearningToBePrecise uses a temporary test driver. These are not necessarily the live GFG submission templates.

The [96-file baseline CI run](https://github.com/vivekashyap49/gfg_chash_code/actions/runs/52883542454) passed. A subsequent audit strengthens the workflow: it requires exactly 96 C# files and at least one runtime assertion per file. See the latest Actions run for results of any later changes.

- [Input Output solutions](Input%20Output/README.md)
- [Data Types solutions](Data%20Types/README.md)

- [Operators solutions](Operators/README.md)
- [Conditional Statement solutions](Conditional%20Statement/README.md)

- [Loops solutions](Loops/README.md)

- [Methods solutions](Methods/README.md)

- [Arrays solutions](Arrays/README.md)

- [String solutions](String/README.md)

- [OOP solutions](OOP/README.md)

- [Advanced Topics solutions](Advanced%20Topics/README.md)

- [DSA solutions](DSA/README.md)

- [BigInteger solutions](BigInteger/README.md)

## Completion status

All 96 screenshot entries across 12 folders now have a C# file. This is file coverage, not 96 confirmed GFG submissions. Twenty files are explicitly provisional; the exact C# track contracts still need review. Other files have matched problem statements or public mirrors, but live GFG judge signatures and acceptance remain unverified. See [verification backlog](VERIFICATION_BACKLOG.md).
