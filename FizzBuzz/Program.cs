namespace FizzBuzz
{
    internal class Program
    {
        /// <summary>
        /// main entry point of the application
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            string input = InputHelper.GetInput();
            try
            {
                FizzBuzzResult result = FizzBuzzDetector.getOverlappings(input);
                Console.WriteLine(result.Print());

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
