using System;
using System.Text;

namespace AkvelonAssessment
{
    /// <summary>
    /// Replaces words with <c>Fizz</c>, <c>Buzz</c> or <c>FizzBuzz</c> based on the 1-based
    /// position of the word in the input text.
    /// </summary>
    /// <remarks>
    /// A word is a maximal run of letters and digits. An apostrophe that sits between two
    /// letters belongs to the word it is inside (so <c>It's</c> is a single word), while every
    /// other character - spaces, newlines, tabs, punctuation and symbols - is a separator.
    /// Separators and words that are not replaced are copied to the output unchanged.
    /// </remarks>
    public class FizzBuzzDetector
    {
        /// <summary>The shortest input the detector accepts, in characters.</summary>
        public const int MinInputLength = 7;

        /// <summary>The longest input the detector accepts, in characters.</summary>
        public const int MaxInputLength = 100;

        /// <summary>
        /// Replaces every third word with <c>Fizz</c>, every fifth word with <c>Buzz</c> and every
        /// fifteenth word with <c>FizzBuzz</c>, keeping all other characters exactly as they were.
        /// </summary>
        /// <param name="input">
        /// The text to process. It must be between <see cref="MinInputLength"/> and
        /// <see cref="MaxInputLength"/> characters long.
        /// </param>
        /// <returns>
        /// A <see cref="FizzBuzzResult"/> holding the transformed text and the number of
        /// replacements of each kind.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="input"/> is <c>null</c> or its length is outside the
        /// allowed range.
        /// </exception>
        public FizzBuzzResult getOverlappings(string input)
        {
            if (input == null)
            {
                throw new ArgumentException("Input cannot be null.", nameof(input));
            }

            if (input.Length < MinInputLength || input.Length > MaxInputLength)
            {
                throw new ArgumentException(
                    "Input length must be between " + MinInputLength + " and " + MaxInputLength +
                    " characters. Actual length: " + input.Length + ".",
                    nameof(input));
            }

            var output = new StringBuilder(input.Length);
            int wordPosition = 0;
            int fizzCount = 0;
            int buzzCount = 0;
            int fizzBuzzCount = 0;

            int index = 0;
            while (index < input.Length)
            {
                if (!IsWordCharacter(input, index))
                {
                    // Separator: copy it through untouched.
                    output.Append(input[index]);
                    index++;
                    continue;
                }

                int wordStart = index;
                while (index < input.Length && IsWordCharacter(input, index))
                {
                    index++;
                }

                string word = input.Substring(wordStart, index - wordStart);
                wordPosition++;

                if (wordPosition % 15 == 0)
                {
                    output.Append("FizzBuzz");
                    fizzBuzzCount++;
                }
                else if (wordPosition % 3 == 0)
                {
                    output.Append("Fizz");
                    fizzCount++;
                }
                else if (wordPosition % 5 == 0)
                {
                    output.Append("Buzz");
                    buzzCount++;
                }
                else
                {
                    output.Append(word);
                }
            }

            return new FizzBuzzResult
            {
                OutputString = output.ToString(),
                FizzCount = fizzCount,
                BuzzCount = buzzCount,
                FizzBuzzCount = fizzBuzzCount
            };
        }

        /// <summary>
        /// Tells whether the character at <paramref name="index"/> is part of a word.
        /// Letters and digits always are; an apostrophe is only part of a word when it sits
        /// between two letters, as in <c>It's</c> or <c>don't</c>.
        /// </summary>
        private static bool IsWordCharacter(string input, int index)
        {
            char current = input[index];
            if (char.IsLetterOrDigit(current))
            {
                return true;
            }

            if (current != '\'' && current != '\u2019')
            {
                return false;
            }

            return index > 0
                && index + 1 < input.Length
                && char.IsLetter(input[index - 1])
                && char.IsLetter(input[index + 1]);
        }
    }
}
