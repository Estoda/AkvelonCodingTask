# AkvelonCodingTask – FizzBuzz
 
A C# console application that replaces words in a string:
 
- every **3rd** word becomes `Fizz`
- every **5th** word becomes `Buzz`
- every **15th** word (3rd and 5th at the same time) becomes `FizzBuzz`
 
The result contains the new string and the number of replacements (coincidences).
 
## Table of contents
 
1. [Requirements](#requirements)
2. [Project structure](#project-structure)
3. [How to run](#how-to-run)
4. [How it works](#how-it-works)
5. [Rules and constraints](#rules-and-constraints)
6. [Example](#example)
7. [Unit tests](#unit-tests)
8. [Design decisions and assumptions](#design-decisions-and-assumptions)
9. [Code style and documentation](#code-style-and-documentation)
 
## Requirements
 
- Visual Studio 2026 (or any IDE / CLI that supports the .NET version in the `.csproj` files)
- The .NET SDK matching the target framework of the projects
- No third-party libraries are used in the application. The test project uses xUnit, which is restored automatically from NuGet when the solution is built.
 
## Project structure
 
```
AkvelonCodingTask.sln
├── AkvelonCodingTask/            Console application
│   ├── FizzBuzzDetector.cs       Main logic (GetOverlappings method)
│   ├── FizzBuzzResult.cs         Result object (output string + count)
│   └── Program.cs                Demo with the example from the task
└── AkvelonCodingTask.Tests/      xUnit test project
    └── FizzBuzzDetectorTests.cs  Unit tests for FizzBuzzDetector
```
 
| File | Purpose |
|---|---|
| `FizzBuzzDetector` | Contains `GetOverlappings(string input)`, which validates the input, finds words, replaces them and counts the replacements. |
| `FizzBuzzResult` | Simple object with two read-only properties: `OutputString` and `Count`. |
| `Program.cs` | Runs the example from the task and prints the result to the console. |
| `FizzBuzzDetectorTests` | Checks the main cases, edge cases and invalid input. |
 
## How to run
 
### Visual Studio
 
1. Open `AkvelonCodingTask.sln`.
2. Set `AkvelonCodingTask` as the startup project.
3. Press **Ctrl+F5** to run the application.
4. Open **Test → Run All Tests** (Ctrl+R, A) to run the unit tests.
 
### Command line
 
```bash
dotnet build
dotnet run --project AkvelonCodingTask
dotnet test
```
 
## How it works
 
`GetOverlappings` reads the input string once, from left to right:
 
1. **Validate** the input (null check and length check).
2. **Split into pieces** by whitespace, without using `Split`. Whitespace characters are copied to the output exactly as they are, so spaces and line breaks are preserved.
3. **Check each piece.** If it has no letter or digit (for example `-` or `...`), it is not a word. It is copied as it is and it is **not counted**.
4. **Count words.** For every real word, the word counter goes up by one.
5. **Decide the replacement:**
   - counter divisible by 15 → `FizzBuzz`
   - counter divisible by 3 → `Fizz`
   - counter divisible by 5 → `Buzz`
   - otherwise the word stays the same
6. **Keep symbols around the word.** Only the letters/digits part is replaced, so `lamb,` becomes `Fizz,`.
7. **Count replacements.** Each `Fizz`, `Buzz` or `FizzBuzz` adds 1 to the count.
 
The FizzBuzz logic uses only loops, the `%` operator and the character checks `char.IsLetterOrDigit` and `char.IsWhiteSpace`. It does not use Regex, `Split`, LINQ or any other built-in FizzBuzz helper, as required by the task.
 
## Rules and constraints
 
| Rule | Behavior |
|---|---|
| Input length must be from 7 to 100 characters | Otherwise `ArgumentOutOfRangeException` is thrown |
| Input cannot be `null` | `ArgumentNullException` is thrown |
| Only alphanumeric words are processed | Pieces without letters or digits are skipped and not counted |
| Other symbols and whitespace | Kept in the output unchanged |
| Counting rule | Fizz = 1, Buzz = 1, FizzBuzz = 1 |
 
## Example
 
**Input**
 
```
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```
 
**Output string**
 
```
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
```
 
**Count:** `9` (5 × Fizz + 3 × Buzz + 1 × FizzBuzz)
 
### Word-by-word view of the example
 
| # | Word | Result | # | Word | Result |
|---|---|---|---|---|---|
| 1 | Mary | Mary | 11 | had | had |
| 2 | had | had | 12 | a | **Fizz** |
| 3 | a | **Fizz** | 13 | little | little |
| 4 | little | little | 14 | lamb | lamb |
| 5 | lamb | **Buzz** | 15 | It's | **FizzBuzz** |
| 6 | Little | **Fizz** | 16 | fleece | fleece |
| 7 | lamb, | lamb, | 17 | was | was |
| 8 | little | little | 18 | white | **Fizz** |
| 9 | lamb | **Fizz** | 19 | as | as |
| 10 | Mary | **Buzz** | 20 | snow | **Buzz** |
 
The text has 20 words. Word 3, 6, 9, 12 and 18 become `Fizz` (5), words 5, 10 and 20 become `Buzz` (3), and word 15 becomes `FizzBuzz` (1). Total: 5 + 3 + 1 = 9.
 
### Usage in code
 
```csharp
var detector = new FizzBuzzDetector();
FizzBuzzResult result = detector.GetOverlappings("one two three four five");
 
Console.WriteLine(result.OutputString); // one two Fizz four Buzz
Console.WriteLine(result.Count);        // 2
```
 
## Unit tests
 
The test project uses **xUnit** and contains 8 tests (the task requires at least 5):
 
| Test | What it checks |
|---|---|
| `TaskExample_ReturnsExpectedResult` | The full example from the task (output string and count 9) |
| `FifteenWords_FifteenthBecomesFizzBuzz` | The 15th word becomes `FizzBuzz` |
| `SymbolOnlyTokens_AreSkipped` | Tokens like `-` are not counted as words |
| `Punctuation_IsKept` | Symbols around a word stay in the output |
| `LessThanThreeWords_NothingChanges` | No replacement when there are fewer than 3 words |
| `NullInput_ThrowsArgumentNullException` | Null input is rejected |
| `TooShortInput_ThrowsArgumentOutOfRangeException` | Input shorter than 7 characters is rejected |
| `TooLongInput_ThrowsArgumentOutOfRangeException` | Input longer than 100 characters is rejected |
 
Run them with **Test → Run All Tests** in Visual Studio or `dotnet test` in the terminal.
 
## Design decisions and assumptions
 
- **What is a word?** A word is any piece of text between whitespace characters that has at least one letter or digit. This is why `It's` is one word and why the example gives exactly 9 replacements.
- **Method name.** The task writes `getOverlappings`. The code uses `GetOverlappings`, which is the standard C# naming style (PascalCase for public methods).
- **Line endings.** The example text is exactly 100 characters when the line breaks are `\n`. With Windows `\r\n` line breaks it is longer than 100 and the length check will throw an exception. The demo and the tests use `\n` for this reason.
- **Result object.** `FizzBuzzResult` is a small class with read-only properties, so the result cannot be changed after it is created.
- **Errors.** Invalid input is reported with standard .NET exceptions instead of returning empty or special values.
 
## Code style and documentation
 
- Public classes, methods and properties have XML documentation comments (`///`).
- Names are descriptive (`wordNumber`, `ProcessToken`, `MinLength`), so the code explains itself.
- Braces are used for every `if` and loop, and methods are kept small.
- Google does not publish an official C# style guide, so the code follows the general Google Style Guide principles (clear names, consistent formatting, useful comments) together with the standard Microsoft C# conventions.
 
---
 
## Author
 
**Ahmed Abdulrahman Mohamed Amin**
Software Engineer 
- Email: ahmedamin20049@gmail.com
- GitHub: [github.com/Estoda](https://www.github.com/Estoda)
- LinkedIn: [linkedin.com/in/ahmed-abdulrahman-amin](https://www.linkedin.com/in/ahmed-abdulrahman-amin)
 