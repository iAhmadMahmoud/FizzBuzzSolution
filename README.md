# FizzBuzzSolution

A .NET console application that replaces words in a text according to FizzBuzz rules.

## What it does

`FizzBuzzDetector.GetOverlappings(string input)` goes through the words of the input and:

| Word position | Replaced with |
|---------------|---------------|
| Every 3rd     | `Fizz`        |
| Every 5th     | `Buzz`        |
| Every 15th    | `FizzBuzz`    |

It returns a `FizzBuzzResult` that contains:

- `Output`: the transformed string
- `FizzCount`, `BuzzCount`, `FizzBuzzCount`: replacements of each kind
- `TotalCount`: the sum of the three counts (Fizz = 1, Buzz = 1, FizzBuzz = 1)

### Rules

- A **word** is a whitespace-delimited token that contains at least one letter or digit (`A-Z`, `a-z`, `0-9`).
- Tokens made only of symbols (like `-` or `...`) are skipped and not counted as words.
- Punctuation around a word (like the comma in `lamb,`) and all whitespace and line breaks are preserved.
- `It's` counts as a single word.
- The input must not be `null` (`ArgumentNullException`).
- The input length must be between 7 and 100 characters (`ArgumentOutOfRangeException`).
- The detection logic uses no built-in string utilities or third-party libraries.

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

Count: `9` (5 Fizz, 3 Buzz, 1 FizzBuzz)

## Project structure

```
FizzBuzzSolution/
├── FizzBuzzSolution.csproj
├── Program.cs                  # Demo and hard-coded unit tests
├── Models/
│   └── FizzBuzzResult.cs       # Result object (output + counts)
└── Services/
    └── FizzBuzzDetector.cs     # FizzBuzz detection logic
```

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

No NuGet packages or other dependencies are needed.

## How to run

From the project folder (the one containing `FizzBuzzSolution.csproj`):

```bash
dotnet run
```

The program does two things:

1. Prints the example above with its counts.
2. Runs the unit tests and prints `[PASS]` or `[FAIL]` for each, then a summary such as `Passed: 11, Failed: 0`.

The exit code is `0` if all tests pass and `1` if any fail.

## Unit tests

The tests are hard-coded in `Program.cs` with a small built-in test runner (no xUnit or other framework). They cover:

- The specification example
- Null input and length validation (too short, too long)
- Boundary lengths (7 and 100 characters)
- Inputs with fewer than three words
- Symbol-only tokens being skipped
- Punctuation and whitespace being preserved
- Words with apostrophes (`It's`)
- The 15th word becoming `FizzBuzz`

## Using the detector in your own code

```csharp
using FizzBuzzSolution.Services;

var detector = new FizzBuzzDetector();
var result = detector.GetOverlappings("one two three four five six");

Console.WriteLine(result.Output);     // one two Fizz four Buzz Fizz
Console.WriteLine(result.TotalCount); // 3
```
