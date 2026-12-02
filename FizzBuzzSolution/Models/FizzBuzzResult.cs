
namespace FizzBuzzSolution.Models;

/// <summary>
/// Represents the output and replacement statistics of a FizzBuzz operation.
/// </summary>
public sealed class FizzBuzzResult
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FizzBuzzResult"/> class.
    /// </summary>
    /// <param name="output">The transformed output string.</param>
    /// <param name="fizzCount">The number of Fizz replacements.</param>
    /// <param name="buzzCount">The number of Buzz replacements.</param>
    /// <param name="fizzBuzzCount">The number of FizzBuzz replacements.</param>
    public FizzBuzzResult(
        string output,
        int fizzCount,
        int buzzCount,
        int fizzBuzzCount)
    {
        Output = output;
        FizzCount = fizzCount;
        BuzzCount = buzzCount;
        FizzBuzzCount = fizzBuzzCount;
    }

    /// <summary>
    /// Gets the transformed output string.
    /// </summary>
    public string Output { get; }

    /// <summary>
    /// Gets the number of Fizz replacements.
    /// </summary>
    public int FizzCount { get; }

    /// <summary>
    /// Gets the number of Buzz replacements.
    /// </summary>
    public int BuzzCount { get; }

    /// <summary>
    /// Gets the number of FizzBuzz replacements.
    /// </summary>
    public int FizzBuzzCount { get; }

    /// <summary>
    /// Gets the total number of replacements.
    /// </summary>
    public int TotalCount => FizzCount + BuzzCount + FizzBuzzCount;
}
