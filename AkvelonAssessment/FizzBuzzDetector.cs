using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkvelonAssessment
{
    public class FizzBuzzDetector
    {

        public FizzBuzzResult getOverlappings(string input)
        {
            if (input == null || input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException(
                    "Input length must be between 7 and 100 characters.");
            }

            string output = "";
            string word = "";

            int wordPosition = 0;
            int fizzCount = 0;
            int buzzCount = 0;
            int fizzBuzzCount = 0;

            for (int i = 0; i < input.Length; i++)
            {
                if (char.IsWhiteSpace(input[i]))
                {
                    if (word != "")
                    {
                        if (IsWord(word))
                        {
                            wordPosition++;

                            if (wordPosition % 15 == 0)
                            {
                                output += SolveWordSymbols(word, "FizzBuzz");
                                fizzBuzzCount++;
                            }
                            else if (wordPosition % 3 == 0)
                            {
                                output += SolveWordSymbols(word, "Fizz");
                                fizzCount++;
                            }
                            else if (wordPosition % 5 == 0)
                            {
                                output += SolveWordSymbols(word, "Buzz");
                                buzzCount++;
                            }
                            else
                            {
                                output += word;
                            }
                        }
                        else
                        {
                            output += word;
                        }

                        word = "";
                    }

                    output += input[i];
                }
                else
                {
                    word += input[i];
                }
            }

            // Process the last word
            if (word != "")
            {
                if (IsWord(word))
                {
                    wordPosition++;

                    if (wordPosition % 15 == 0)
                    {
                        output += SolveWordSymbols(word, "FizzBuzz");
                        fizzBuzzCount++;
                    }
                    else if (wordPosition % 3 == 0)
                    {
                        output += SolveWordSymbols(word, "Fizz");
                        fizzCount++;
                    }
                    else if (wordPosition % 5 == 0)
                    {
                        output += SolveWordSymbols(word, "Buzz");
                        buzzCount++;
                    }
                    else
                    {
                        output += word;
                    }
                }
                else
                {
                    output += word;
                }
            }

            return new FizzBuzzResult
            {
                OutputString = output,
                FizzCount = fizzCount,
                BuzzCount = buzzCount,
                FizzBuzzCount = fizzBuzzCount
            };
        }

        private bool IsWord(string word)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (char.IsLetterOrDigit(word[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private string SolveWordSymbols(string word, string replacement)
        {
            int start = 0;
            int end = word.Length - 1;

            while (start < word.Length && !char.IsLetterOrDigit(word[start]))
            {
                start++;
            }

            while (end >= 0 && !char.IsLetterOrDigit(word[end]))
            {
                end--;
            }

            string before = word.Substring(0, start);
            string after = word.Substring(end + 1);

            return before + replacement + after;
        }
    }
}

