# AkvelonCodingTask – FizzBuzz

A C# console app that replaces words in a string:

- every 3rd word becomes `Fizz`
- every 5th word becomes `Buzz`
- every 15th word becomes `FizzBuzz`

The result has the new string and the number of replacements (Fizz = 1, Buzz = 1, FizzBuzz = 1).

## Project structure

```
AkvelonCodingTask.sln
├── AkvelonCodingTask/            Console app
│   ├── FizzBuzzDetector.cs       Main logic (GetOverlappings)
│   ├── FizzBuzzResult.cs         Result object (OutputString, Count)
│   └── Program.cs                Runs the example from the task
└── AkvelonCodingTask.Tests/      xUnit tests
    └── FizzBuzzDetectorTests.cs
```

## How to run

In Visual Studio: open `AkvelonCodingTask.sln`, press **Ctrl+F5** to run the app, and use **Test → Run All Tests** to run the tests.

Or from the command line:

```bash
dotnet run --project AkvelonCodingTask
dotnet test
```

## Rules

- Input length must be from 7 to 100 characters, otherwise `ArgumentOutOfRangeException` is thrown.
- Input cannot be `null`, otherwise `ArgumentNullException` is thrown.
- Only words with letters or digits are counted. Other symbols and whitespace are kept as they are and skipped (for example `lamb,` becomes `Fizz,`, and `-` is not counted).
- No Regex, `Split` or LINQ is used for the FizzBuzz logic.

## Example

Input:

```
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```

Output:

```
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
```

Count: `9`

## Tests

The test project has 8 xUnit tests: the task example, the 15th word, symbol-only tokens, punctuation, fewer than 3 words, null input, too short input and too long input.

## Notes

- The method is named `GetOverlappings` (C# PascalCase style) instead of `getOverlappings`.
- The example is exactly 100 characters with `\n` line breaks. With Windows `\r\n` it is longer than 100 and the length check throws.

## Author

**Ahmed Abdulrahman Mohamed Amin** – Software Engineer

- Email: ahmedamin20049@gmail.com
- GitHub: [github.com/Estoda](https://www.github.com/Estoda)
- LinkedIn: [linkedin.com/in/ahmed-abdulrahman-amin](https://www.linkedin.com/in/ahmed-abdulrahman-amin)
