using FizzBuzzSolution.Models;
using FizzBuzzSolution.Services;

namespace FizzBuzzSolution;

/// <summary>
/// Entry point. Shows the specification example and runs the hard-coded unit tests.
/// </summary>
public static class Program
{
    private const string SpecInput =
        "Mary had a little lamb\n" +
        "Little lamb, little lamb\n" +
        "Mary had a little lamb\n" +
        "It's fleece was white as snow";

    private const string SpecExpected =
        "Mary had Fizz little Buzz\n" +
        "Fizz lamb, little Fizz\n" +
        "Buzz had Fizz little lamb\n" +
        "FizzBuzz fleece was Fizz as Buzz";

    private static int _passed;
    private static int _failed;

    /// <summary>
    /// Runs the demo and all tests. Returns 0 when all tests pass, otherwise 1.
    /// </summary>
    public static int Main()
    {
        RunDemo();

        Console.WriteLine("Running FizzBuzzDetector unit tests...\n");

        Run(nameof(SpecificationExample), SpecificationExample);
        Run(nameof(NullInputThrowsArgumentNullException), NullInputThrowsArgumentNullException);
        Run(nameof(TooShortInputThrowsArgumentOutOfRange), TooShortInputThrowsArgumentOutOfRange);
        Run(nameof(TooLongInputThrowsArgumentOutOfRange), TooLongInputThrowsArgumentOutOfRange);
        Run(nameof(BoundaryLengthsAreAccepted), BoundaryLengthsAreAccepted);
        Run(nameof(FewerThanThreeWordsIsUnchanged), FewerThanThreeWordsIsUnchanged);
        Run(nameof(SymbolOnlyTokensAreSkipped), SymbolOnlyTokensAreSkipped);
        Run(nameof(PunctuationAroundWordIsPreserved), PunctuationAroundWordIsPreserved);
        Run(nameof(ApostropheWordIsSingleWord), ApostropheWordIsSingleWord);
        Run(nameof(FifteenthWordBecomesFizzBuzz), FifteenthWordBecomesFizzBuzz);
        Run(nameof(WhitespaceIsPreserved), WhitespaceIsPreserved);

        Console.WriteLine($"\nPassed: {_passed}, Failed: {_failed}");
        return _failed == 0 ? 0 : 1;
    }

    private static void RunDemo()
    {
        var detector = new FizzBuzzDetector();
        FizzBuzzResult result = detector.GetOverlappings(SpecInput);

        Console.WriteLine("Input:");
        Console.WriteLine(SpecInput);
        Console.WriteLine("\nOutput:");
        Console.WriteLine(result.Output);
        Console.WriteLine($"\nFizz: {result.FizzCount}, Buzz: {result.BuzzCount}, FizzBuzz: {result.FizzBuzzCount}");
        Console.WriteLine($"Count: {result.TotalCount}\n");
        Console.WriteLine("----------------------------------------\n");
    }

    // ----------------------------------------------------------------------
    // Unit tests
    // ----------------------------------------------------------------------

    private static void SpecificationExample()
    {
        FizzBuzzResult result = new FizzBuzzDetector().GetOverlappings(SpecInput);

        AssertEqual(SpecExpected, result.Output);
        AssertEqual(5, result.FizzCount);
        AssertEqual(3, result.BuzzCount);
        AssertEqual(1, result.FizzBuzzCount);
        AssertEqual(9, result.TotalCount);
    }

    private static void NullInputThrowsArgumentNullException()
    {
        AssertThrows<ArgumentNullException>(() => new FizzBuzzDetector().GetOverlappings(null!));
    }

    private static void TooShortInputThrowsArgumentOutOfRange()
    {
        AssertThrows<ArgumentOutOfRangeException>(() => new FizzBuzzDetector().GetOverlappings(""));
        AssertThrows<ArgumentOutOfRangeException>(() => new FizzBuzzDetector().GetOverlappings("abcdef")); // 6 chars
    }

    private static void TooLongInputThrowsArgumentOutOfRange()
    {
        string input = new string('a', 101);
        AssertThrows<ArgumentOutOfRangeException>(() => new FizzBuzzDetector().GetOverlappings(input));
    }

    private static void BoundaryLengthsAreAccepted()
    {
        FizzBuzzResult min = new FizzBuzzDetector().GetOverlappings("abcdefg"); // 7 chars
        FizzBuzzResult max = new FizzBuzzDetector().GetOverlappings(new string('a', 100)); // 100 chars

        AssertEqual("abcdefg", min.Output);
        AssertEqual(0, min.TotalCount);
        AssertEqual(100, max.Output.Length);
        AssertEqual(0, max.TotalCount);
    }

    private static void FewerThanThreeWordsIsUnchanged()
    {
        FizzBuzzResult result = new FizzBuzzDetector().GetOverlappings("hello world");

        AssertEqual("hello world", result.Output);
        AssertEqual(0, result.TotalCount);
    }

    private static void SymbolOnlyTokensAreSkipped()
    {
        // "-" and "..." are not words, so "c" is still the third word.
        FizzBuzzResult result = new FizzBuzzDetector().GetOverlappings("a - b ... c d");

        AssertEqual("a - b ... Fizz d", result.Output);
        AssertEqual(1, result.FizzCount);
        AssertEqual(1, result.TotalCount);
    }

    private static void PunctuationAroundWordIsPreserved()
    {
        FizzBuzzResult result = new FizzBuzzDetector().GetOverlappings("one two (three), four");

        AssertEqual("one two (Fizz), four", result.Output);
        AssertEqual(1, result.TotalCount);
    }

    private static void ApostropheWordIsSingleWord()
    {
        // "It's" must count as ONE word, so "c" is the third word.
        FizzBuzzResult result = new FizzBuzzDetector().GetOverlappings("It's b c d");

        AssertEqual("It's b Fizz d", result.Output);
        AssertEqual(1, result.TotalCount);
    }

    private static void FifteenthWordBecomesFizzBuzz()
    {
        FizzBuzzResult result = new FizzBuzzDetector().GetOverlappings("a b c d e f g h i j k l m n o");

        // Words 3, 6, 9, 12 -> Fizz; 5, 10 -> Buzz; 15 -> FizzBuzz.
        AssertEqual("a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz", result.Output);
        AssertEqual(4, result.FizzCount);
        AssertEqual(2, result.BuzzCount);
        AssertEqual(1, result.FizzBuzzCount);
        AssertEqual(7, result.TotalCount);
    }

    private static void WhitespaceIsPreserved()
    {
        FizzBuzzResult result = new FizzBuzzDetector().GetOverlappings("one  two\t three   four");

        AssertEqual("one  two\t Fizz   four", result.Output);
        AssertEqual(1, result.TotalCount);
    }

    // ----------------------------------------------------------------------
    // Minimal test runner and assertions
    // ----------------------------------------------------------------------

    private static void Run(string name, Action test)
    {
        try
        {
            test();
            _passed++;
            Console.WriteLine($"[PASS] {name}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"[FAIL] {name}: {ex.Message}");
        }
    }

    private static void AssertEqual(string expected, string actual)
    {
        if (expected != actual)
        {
            throw new InvalidOperationException($"Expected <{expected}> but was <{actual}>.");
        }
    }

    private static void AssertEqual(int expected, int actual)
    {
        if (expected != actual)
        {
            throw new InvalidOperationException($"Expected <{expected}> but was <{actual}>.");
        }
    }

    private static void AssertThrows<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Expected {typeof(TException).Name} but got {ex.GetType().Name}.");
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name} but nothing was thrown.");
    }
}