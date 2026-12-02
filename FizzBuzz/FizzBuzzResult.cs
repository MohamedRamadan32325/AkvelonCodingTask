
namespace FizzBuzz
{

    /// <summary>
    /// class to hold the result of the FizzBuzz  replacement
    /// </summary>
    public class FizzBuzzResult
    {
       
        public FizzBuzzResult(string answer, int overlappings)
        {
            Answer = answer;
            Overlappings = overlappings;
        }
        public int Overlappings { get; private set; }
        public string Answer { get; private set; }
        public string Print()
        {
            return $"output string:\n{Answer}\n\n" +
                    $"count: {Overlappings}";
        }
    }
}
