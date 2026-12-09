using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkvelonAssessment
{
    public class FizzBuzzResult
    {
        public string OutputString { get; set; } = string.Empty;

        public int FizzCount { get; set; }
        public int BuzzCount { get; set; }
        public int FizzBuzzCount { get; set; }

        public int Count => FizzCount + BuzzCount + FizzBuzzCount;
    }
}
