namespace AkvelonAssessment.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

        [Fact]
        public void ShouldReplaceThirdWordWithFizz()
        {
            var result = _detector.getOverlappings("One two three");

            Assert.Equal("One two Fizz", result.OutputString);
            Assert.Equal(1, result.FizzCount);
            Assert.Equal(0, result.BuzzCount);
            Assert.Equal(0, result.FizzBuzzCount);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void ShouldReplaceFifthWordWithBuzz()
        {
            var result = _detector.getOverlappings("One two three four five");

            Assert.Equal("One two Fizz four Buzz", result.OutputString);
            Assert.Equal(1, result.BuzzCount);
        }

        [Fact]
        public void ShouldReplaceFifteenthWordWithFizzBuzz()
        {
            var input = "One two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen";

            var result = _detector.getOverlappings(input);

            Assert.EndsWith("FizzBuzz", result.OutputString);
            Assert.Equal(1, result.FizzBuzzCount);
        }

        [Fact]
        public void ShouldPreservePunctuation()
        {
            var result = _detector.getOverlappings("One two (three) four five");

            Assert.Equal("One two (Fizz) four Buzz", result.OutputString);
        }

        [Fact]
        public void ShouldPreserveWhitespace()
        {
            var result = _detector.getOverlappings("One  two\nthree");

            Assert.Equal("One  two\nFizz", result.OutputString);
        }

        [Fact]
        public void ShouldReturnCorrectTotalCount()
        {
            var input = "One two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen";

            var result = _detector.getOverlappings(input);

            Assert.Equal(7, result.Count);
        }

        [Fact]
        public void ShouldThrowExceptionWhenInputIsTooShort()
        {
            Assert.Throws<ArgumentException>(
                () => _detector.getOverlappings("Hello"));
        }

        [Fact]
        public void ShouldThrowExceptionWhenInputIsTooLong()
        {
            string input = new string('a', 101);

            Assert.Throws<ArgumentException>(
                () => _detector.getOverlappings(input));
        }

    }
}
