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

## Technologies
- C#
- .NET 9
- xUnit

## Testing
Run all unit tests using:

```bash
dotnet test
```

Includes 8 unit tests covering replacements, punctuation, whitespace, and input validation.