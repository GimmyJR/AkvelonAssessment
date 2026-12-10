using System;
using System.IO;

namespace AkvelonAssessment
{
    /// <summary>
    /// The console demo: the sample text from the assessment brief, run through
    /// <see cref="FizzBuzzDetector"/>.
    /// </summary>
    public static class Demo
    {
        /// <summary>
        /// The sample text from the brief: four lines joined with a single newline, 100 characters
        /// in total, which is exactly the longest input the detector accepts.
        /// </summary>
        public const string SampleInput =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        /// <summary>
        /// Runs the demo and writes the transformed text and the replacement count to
        /// <paramref name="writer"/>.
        /// </summary>
        /// <param name="writer">Where the demo output is written.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="writer"/> is null.</exception>
        public static void Run(TextWriter writer)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            var detector = new FizzBuzzDetector();
            FizzBuzzResult result = detector.getOverlappings(SampleInput);

            writer.WriteLine("output string:");
            writer.WriteLine(result.OutputString);
            writer.WriteLine("count: " + result.Count);
        }
    }
}
