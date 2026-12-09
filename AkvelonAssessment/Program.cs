using AkvelonAssessment;

string input = @"Mary had a little lamb

Little lamb, little lamb

Mary had a little lamb

It's fleece was white as snow";

FizzBuzzDetector detector = new FizzBuzzDetector();

FizzBuzzResult result = detector.getOverlappings(input);

Console.WriteLine("output string:");
Console.WriteLine(result.OutputString);

Console.WriteLine("count: " + result.Count);