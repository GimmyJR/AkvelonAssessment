using AkvelonAssessment;

namespace AkvelonAssessment.Tests
{
    /// <summary>
    /// Tests for <see cref="FizzBuzzDetector.getOverlappings"/>.
    /// Every test asserts the whole output string, not just the counts, so a change that
    /// drops or reorders characters fails here.
    /// </summary>
    public class FizzBuzzDetectorTests
    {
        private const string BriefSample =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

        [Fact]
        public void BriefSample_ProducesExpectedOutputAndCounts()
        {
            FizzBuzzResult result = _detector.getOverlappings(BriefSample);

            Assert.Equal(
                "Mary had Fizz little Buzz\n" +
                "Fizz lamb, little Fizz\n" +
                "Buzz had Fizz little lamb\n" +
                "FizzBuzz fleece was Fizz as Buzz",
                result.OutputString);
            Assert.Equal(5, result.FizzCount);
            Assert.Equal(3, result.BuzzCount);
            Assert.Equal(1, result.FizzBuzzCount);
            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void BriefSample_IsOneHundredCharacters_AndIsAccepted()
        {
            Assert.Equal(100, BriefSample.Length);

            FizzBuzzResult result = _detector.getOverlappings(BriefSample);

            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void WordsTouchingPunctuation_AreReplacedAndPunctuationIsKept()
        {
            FizzBuzzResult result = _detector.getOverlappings("One, two. three; four: five!");

            Assert.Equal("One, two. Fizz; four: Buzz!", result.OutputString);
            Assert.Equal(1, result.FizzCount);
            Assert.Equal(1, result.BuzzCount);
            Assert.Equal(0, result.FizzBuzzCount);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void PunctuationWithoutSpaces_StillSeparatesWords()
        {
            FizzBuzzResult result = _detector.getOverlappings("hello,world foo");

            Assert.Equal("hello,world Fizz", result.OutputString);
            Assert.Equal(1, result.FizzCount);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void ApostropheBetweenLetters_KeepsOneWord()
        {
            FizzBuzzResult result = _detector.getOverlappings("Don't stop, won't stop");

            Assert.Equal("Don't stop, Fizz stop", result.OutputString);
            Assert.Equal(1, result.FizzCount);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void ApostropheAtWordEnd_IsTreatedAsSeparatorAndPreserved()
        {
            FizzBuzzResult result = _detector.getOverlappings("James' book is here");

            Assert.Equal("James' book Fizz here", result.OutputString);
            Assert.Equal(1, result.FizzCount);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void FifteenthWord_BecomesFizzBuzz_AndIsNotCountedAsFizz()
        {
            FizzBuzzResult result = _detector.getOverlappings(
                "1 2 3 4 5 6 7 8 9 10 11 12 13 14 15");

            Assert.Equal(
                "1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz",
                result.OutputString);
            Assert.Equal(4, result.FizzCount);
            Assert.Equal(2, result.BuzzCount);
            Assert.Equal(1, result.FizzBuzzCount);
            Assert.Equal(7, result.Count);
        }

        [Fact]
        public void WhitespaceAndTabs_ArePreservedExactly()
        {
            FizzBuzzResult result = _detector.getOverlappings("One  two\nthree\tfour");

            Assert.Equal("One  two\nFizz\tfour", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void InputWithNoLettersOrDigits_HasNoWords()
        {
            FizzBuzzResult result = _detector.getOverlappings("!@#$%^&");

            Assert.Equal("!@#$%^&", result.OutputString);
            Assert.Equal(0, result.Count);
        }

        [Fact]
        public void SevenCharacters_IsTheShortestAcceptedInput()
        {
            FizzBuzzResult result = _detector.getOverlappings("a b c d");

            Assert.Equal("a b Fizz d", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void SixCharacters_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => _detector.getOverlappings("a b cd"));
        }

        [Fact]
        public void OneHundredCharacters_IsTheLongestAcceptedInput()
        {
            string input = new string('a', 100);

            FizzBuzzResult result = _detector.getOverlappings(input);

            Assert.Equal(input, result.OutputString);
            Assert.Equal(0, result.Count);
        }

        [Fact]
        public void OneHundredAndOneCharacters_IsRejected()
        {
            string input = new string('a', 101);

            Assert.Throws<ArgumentException>(() => _detector.getOverlappings(input));
        }

        [Fact]
        public void Null_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => _detector.getOverlappings(null!));
        }
    }
}
