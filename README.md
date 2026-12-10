# Akvelon FizzBuzz Assessment

A C# implementation that replaces alphanumeric words based on their position:

- Every 3rd word → `Fizz`
- Every 5th word → `Buzz`
- Every 15th word → `FizzBuzz`

Punctuation and whitespace are preserved.

## Constraints
- Input length: 7–100 characters.
- Input cannot be null.
- Only alphanumeric words are processed.

## How words are counted

A word is a run of letters and digits. Any other character separates words, including
spaces, tabs, newlines and punctuation, so `hello,world` is two words.

One exception: an apostrophe between two letters stays inside the word, so `It's` and
`don't` each count as one word. An apostrophe at the edge of a word is punctuation, as in
`James' book` (the `'` is kept, `James` is the word).

Everything that is not replaced is copied to the output character for character.

## Technologies
- C#
- .NET 9
- xUnit

## Run the demo

From the repository root:

```bash
dotnet run --project AkvelonAssessment
```

The demo runs the sample text from the brief (four lines joined by newlines, 100
characters, which is the maximum allowed length):

```
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```

Expected console output:

```
output string:
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
count: 9
```

That is 5 `Fizz` replacements (words 3, 6, 9, 12, 18), 3 `Buzz` replacements (words 5, 10,
20) and 1 `FizzBuzz` (word 15, `It's`), 9 in total.

## Use it from code

```csharp
using AkvelonAssessment;

var detector = new FizzBuzzDetector();
FizzBuzzResult result = detector.getOverlappings("One two three four five");

Console.WriteLine(result.OutputString); // One two Fizz four Buzz
Console.WriteLine(result.Count);        // 2
```

`FizzBuzzResult` exposes `OutputString`, `FizzCount`, `BuzzCount`, `FizzBuzzCount` and the
total `Count`.

## Testing
Run all unit tests using:

```bash
dotnet test
```

The suite asserts full output strings, not just counts, and covers the brief's sample,
punctuation next to words, apostrophes, the 7 and 100 character limits, null input, and a
smoke test of the console demo.
