
using System.Text;

namespace FizzBuzz
{

    /// <summary>
    /// logic for detecting and replacing FizzBuzz words
    /// </summary>
    public static class FizzBuzzDetector
    {
        private const int MinLength = 7;
        private const int MaxLength = 100;
        private const string Fizz = "Fizz";
        private const string Buzz = "Buzz";
        private const string FizzBuzz = "FizzBuzz";
        /// <summary>
        /// Replace every 3rd word with "Fizz", every 5th word with "Buzz", and every 15th word with "FizzBuzz".
        /// </summary>
        /// <param name="input">string to process</param>
        /// <returns>A FizzBuzzResult object containing the processed string and the number of replacements made.</returns>
        public static FizzBuzzResult getOverlappings(string input)
        {
            int numberOfWords = 0;
            int overlappings = 0;

            // check if the input length is within the constraints 
            if (input is null)
            {
                throw new ArgumentNullException(nameof(input), "Input cannot be null.");
            }
            if (input.Length < MinLength || input.Length > MaxLength)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(input), $"Input length must be between {MinLength} and {MaxLength} characters.");
            }
            StringBuilder answer = new StringBuilder();
            int size = input.Length;
            int start = 0;
            while (start < size)
            {
                // first : check whitespaces 
                if (IsWhiteSpace(input[start]))
                {
                    answer.Append(input[start]);
                    start++;
                    continue;
                }
                // second : idetifing sequence of charactersand check if it  alphanumeric word or not
                int end = start;
                bool isThisAlphaNumeric = false;
                while (end < size && !IsWhiteSpace(input[end]))
                {
                    if (isThisCharacterOrDigit(input[end]))
                    {
                        isThisAlphaNumeric = true;
                    }
                    end++;
                }
                // third : Process the current string if it a word
                if (isThisAlphaNumeric)
                {
                    ++numberOfWords;
                    // check if the current word is 3rd , 5th or 15th word
                    bool isFizz = (numberOfWords % 3 == 0),
                         isBuzz = (numberOfWords % 5 == 0);
                    if (isBuzz && isFizz)
                    {
                        answer.Append(FizzBuzz);
                        ++overlappings;
                    }
                    else if (isFizz)
                    {
                        answer.Append(Fizz);
                        ++overlappings;
                    }
                    else if (isBuzz)
                    {
                        answer.Append(Buzz);
                        ++overlappings;
                    }
                    // not a fizzbuzz word , just append the original word
                    else
                    {
                        for (int i = start; i < end; ++i)
                        {

                            answer.Append(input[i]);
                        }

                    }

                }
                else
                {
                    // not an alphanumeric , just append the original string
                    for (int i = start; i < end; ++i)
                        answer.Append(input[i]);

                }
                start = end;

            }
            return new FizzBuzzResult(answer.ToString(), overlappings);
        }
        /// <summary>
        /// check if the input character is a whitespace character
        /// </summary>
        /// <param name="input">current character</param>
        /// <returns>True if the character is a whitespace character; otherwise, false.</returns>
        private static bool IsWhiteSpace(char ch)
        {
            return ch == ' ' || ch == '\t' || ch == '\n' || ch == '\r';
        }
        /// <summary>
        /// check if the input character is an alphanumeric character or not.
        /// </summary>
        /// <param name="ch">Input character</param>
        /// <returns>True if the character is alphanumeric, otherwise, false.</returns>
        private static bool isThisCharacterOrDigit(char ch)
        {
            if ((ch >= 'a' && ch <= 'z') || 
                (ch >= 'A' && ch <= 'Z') ||
                (ch >= '0' && ch <= '9'))
                return true;
            return false;
        }
    }
}
