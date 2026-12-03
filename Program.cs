using AkvelonCodingTask;

string input = "Mary had a little lamb\n" +
               "Little lamb, little lamb\n" +
               "Mary had a little lamb\n" +
               "It's fleece was white as snow";

var detector = new FizzBuzzDetector();
FizzBuzzResult result = detector.GetOverlappings(input);

Console.WriteLine(result.OutputString);
Console.WriteLine($"count: {result.Count}");