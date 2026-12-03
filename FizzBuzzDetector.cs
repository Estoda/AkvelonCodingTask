using System.Text;
namespace AkvelonCodingTask;

public class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;

    public FizzBuzzResult GetOverlappings(string input)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        if (input.Length < MinLength || input.Length > MaxLength)
            throw new ArgumentOutOfRangeException(nameof(input), "Length must be between 7 and 100.");

        var output = new StringBuilder();
        var token = new StringBuilder();
        int wordNumber = 0;
        int count = 0;

        foreach(char c in input)
            if (char.IsWhiteSpace(c))
            {
                output.Append(ProcessToken(token.ToString()));
                token.Clear();
                output.Append(c);
            }
            else
                token.Append(c);
        output.Append(ProcessToken(token.ToString()));

        return new FizzBuzzResult(output.ToString(), count);

        string ProcessToken(string text)
        {
            int first = 0;
            while (first < text.Length && !char.IsLetterOrDigit(text[first])) 
                first++;

            if (first == text.Length)
                return text;

            int last = text.Length - 1;
            while (!char.IsLetterOrDigit(text[last]))
                last--;

            wordNumber++;

            string replacement = "";
            if (wordNumber % 15 == 0)
                replacement = "FizzBuzz";
            else if (wordNumber % 3 == 0)
                replacement = "Fizz";
            else if (wordNumber % 5 == 0)
                replacement = "Buzz";

            if (replacement == "")
                return text;

            count++;

            return text.Substring(0, first) + replacement + text.Substring(last + 1);
        }
    }
}
