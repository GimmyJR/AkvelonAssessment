using AkvelonAssessment;

namespace AkvelonAssessment.Tests
{
    /// <summary>
    /// Smoke test for the console entry point: the demo must run on a valid input and print
    /// the whole expected result.
    /// </summary>
    public class DemoSmokeTests
    {
        [Fact]
        public void DemoInput_IsOneHundredCharacters()
        {
            Assert.Equal(100, Demo.SampleInput.Length);
        }

        [Fact]
        public void Demo_WritesExpectedConsoleOutput()
        {
            using var writer = new StringWriter();

            Demo.Run(writer);

            string newLine = Environment.NewLine;
            string expected =
                "output string:" + newLine +
                "Mary had Fizz little Buzz" + newLine +
                "Fizz lamb, little Fizz" + newLine +
                "Buzz had Fizz little lamb" + newLine +
                "FizzBuzz fleece was Fizz as Buzz" + newLine +
                "count: 9" + newLine;

            Assert.Equal(expected, writer.ToString());
        }
    }
}
