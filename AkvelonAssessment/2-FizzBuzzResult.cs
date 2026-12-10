namespace AkvelonAssessment
{
    /// <summary>
    /// The outcome of a call to <see cref="FizzBuzzDetector.getOverlappings"/>.
    /// </summary>
    public class FizzBuzzResult
    {
        /// <summary>The transformed text, with replacements applied and everything else preserved.</summary>
        public string OutputString { get; set; } = string.Empty;

        /// <summary>How many words were replaced with <c>Fizz</c>.</summary>
        public int FizzCount { get; set; }

        /// <summary>How many words were replaced with <c>Buzz</c>.</summary>
        public int BuzzCount { get; set; }

        /// <summary>How many words were replaced with <c>FizzBuzz</c>.</summary>
        public int FizzBuzzCount { get; set; }

        /// <summary>The total number of words that were replaced.</summary>
        public int Count => FizzCount + BuzzCount + FizzBuzzCount;
    }
}
