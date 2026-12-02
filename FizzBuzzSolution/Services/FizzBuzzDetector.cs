using FizzBuzzSolution.Models;

namespace FizzBuzzSolution.Services;

/// <summary>
/// Detects and replaces words according to FizzBuzz rules.
/// </summary>
/// <remarks>
/// A word is a whitespace-delimited token that contains at least one letter or digit.
/// Surrounding punctuation and all whitespace are preserved.
/// </remarks>
public sealed class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;
    private const int FizzDivisor = 3;
    private const int BuzzDivisor = 5;
    private const int FizzBuzzDivisor = 15;
    private const int MaxReplacementLength = 8; // Length of "FizzBuzz".

    private const string FizzReplacement = "Fizz";
    private const string BuzzReplacement = "Buzz";
    private const string FizzBuzzReplacement = "FizzBuzz";

    /// <summary>
    /// Replaces every third word with Fizz, every fifth with Buzz and every fifteenth with FizzBuzz.
    /// </summary>
    /// <param name="input">Non-null string whose length is between 7 and 100 inclusive.</param>
    /// <returns>A <see cref="FizzBuzzResult"/> with the output string and match counts.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="input"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the length is outside 7..100.</exception>
    public FizzBuzzResult GetOverlappings(string input)
    {
        Validate(input);

        char[] buffer = new char[input.Length * MaxReplacementLength];
        int length = 0;
        int wordCnt = 0;
        int fizzCnt = 0;
        int buzzCnt = 0;
        int fizzBuzzCnt = 0;
        int index = 0;

        while (index < input.Length)
        {
            if (IsWhitespace(input[index]))
            {
                buffer[length++] = input[index++];
                continue;
            }

            int tokenStart = index;
            while (index < input.Length && !IsWhitespace(input[index]))
            {
                index++;
            }

            int tokenEnd = index; // Exclusive.
            int wordStart = tokenStart;
            while (wordStart < tokenEnd && !IsAlphaNumeric(input[wordStart]))
            {
                wordStart++;
            }

            if (wordStart == tokenEnd)
            {
                // Symbols only: skipped and not counted as a word.
                length = Copy(input, tokenStart, tokenEnd, buffer, length);
                continue;
            }

            int wordEnd = tokenEnd; // Exclusive.
            while (!IsAlphaNumeric(input[wordEnd - 1]))
            {
                wordEnd--;
            }

            wordCnt++;
            length = Copy(input, tokenStart, wordStart, buffer, length); // Leading punctuation.

            if (wordCnt % FizzBuzzDivisor == 0)
            {
                length = Copy(FizzBuzzReplacement, 0, FizzBuzzReplacement.Length, buffer, length);
                fizzBuzzCnt++;
            }
            else if (wordCnt % FizzDivisor == 0)
            {
                length = Copy(FizzReplacement, 0, FizzReplacement.Length, buffer, length);
                fizzCnt++;
            }
            else if (wordCnt % BuzzDivisor == 0)
            {
                length = Copy(BuzzReplacement, 0, BuzzReplacement.Length, buffer, length);
                buzzCnt++;
            }
            else
            {
                length = Copy(input, wordStart, wordEnd, buffer, length);
            }

            length = Copy(input, wordEnd, tokenEnd, buffer, length); // Trailing punctuation.
        }

        return new FizzBuzzResult(new string(buffer, 0, length), fizzCnt, buzzCnt, fizzBuzzCnt);
    }

    private static void Validate(string input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
        }

        if (input.Length < MinLength || input.Length > MaxLength)
        {
            throw new ArgumentOutOfRangeException(
                nameof(input), input.Length, "Input length must be between 7 and 100.");
        }
    }

    private static bool IsWhitespace(char c)
    {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r';
    }

    private static bool IsAlphaNumeric(char c)
    {
        return (c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }

    /// <summary>Copies source[start..end) into target and returns the new target length.</summary>
    private static int Copy(string source, int start, int end, char[] target, int targetIndex)
    {
        for (int i = start; i < end; i++)
        {
            target[targetIndex++] = source[i];
        }

        return targetIndex;
    }
}