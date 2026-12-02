using System.Text;

namespace FizzBuzz
{
    /// <summary>
    /// helper class to handle multiple line input from the console.
    /// </summary>
    public static class InputHelper
    {
        /// <summary>
        /// Gets the input from the console , until an empty line is entered.
        /// </summary>
        /// <returns>A final string containing all the input lines in formatting paragraph.</returns>
        public static string GetInput()
        {
            StringBuilder finalInput = new StringBuilder();
            string? line = Console.ReadLine();

            while (!string.IsNullOrEmpty(line))
            {
                if (finalInput.Length > 0)
                {
                    finalInput.Append('\n');
                }

                finalInput.Append(line);
                line = Console.ReadLine();
            }

            return finalInput.ToString();
        }
    }
}
