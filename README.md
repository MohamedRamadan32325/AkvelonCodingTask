# FizzBuzz Detector

A C# console application that replaces every 3rd word of a text with `Fizz`, every 5th word with `Buzz`, and every 15th word with `FizzBuzz`.

## Rules

- Input must not be null and must be 7 to 100 characters long. Otherwise
  `getOverlappings` throws `ArgumentNullException` or `ArgumentOutOfRangeException`.
- Input length is measured on the raw string, with lines separated by a single `\n`
  and no trailing line break.
- A word is that contains at least one letter or digit.
- A replaced word is swapped as a whole, including attached punctuation.
- The count is the number of Fizz, Buzz and FizzBuzz replacements, each counted as 1.

## Requirements

- .NET 9 SDK

## Build, run and test

Run these from the repository root, next to `AkvelonCodingTask.sln`:

```bash
dotnet build
dotnet run --project FizzBuzz
dotnet test
```

When running, type or paste the text and press Enter on an empty line to finish.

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
output string: 
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz

count: 9

```

## Project structure

- `FizzBuzz/FizzBuzzDetector.cs`: detection and replacement logic.
- `FizzBuzz/FizzBuzzResult.cs`: result object , output string and count
- `FizzBuzz/InputHelper.cs`: reads multi-line console input
- `FizzBuzz/Program.cs`: application entry point
- `FizzBuzz.Tests/FizzBuzzDetectorTests.cs`: xUnit tests
- `AkvelonCodingTask.sln`: solution file
