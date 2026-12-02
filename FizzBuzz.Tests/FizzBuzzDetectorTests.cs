namespace FizzBuzz.Tests
{
    /// <summary>
    /// Unit tests for the FizzBuzzDetector class.
    /// </summary>
    public class FizzBuzzDetectorTests
    {
        [Fact]
        public void GetOverlappings_ShouldReturnFailedResult_ForNullInput()
        {

            string? input = null;


            var exception = Assert.Throws<ArgumentNullException>(
                                         () => FizzBuzzDetector.getOverlappings(input!));

            Assert.Equal("Input cannot be null. (Parameter 'input')", exception.Message);
        }
        [Fact]
        public void GetOverlappings_ShouldReturnFailedResult_ForInputSmallerThanConstraints()
        {
            string input = "aaa";

            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                                         () => FizzBuzzDetector.getOverlappings(input));

            Assert.Equal("Input length must be between 7 and 100 characters. (Parameter 'input')", exception.Message);

        }
        [Fact]
        public void GetOverlappings_ShouldReturnFailedResult_ForInputGreaterThanConstraints()
        {
            string input = new string('m', 101);
            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                                         () => FizzBuzzDetector.getOverlappings(input));
            Assert.Equal("Input length must be between 7 and 100 characters. (Parameter 'input')", exception.Message);
        }
        [Fact]
        public void GetOverlappings_ShouldReturnFizzBuzzResult_ForValidInput()
        {
            
            string input = "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow";
            string expectedOutput = "Mary had Fizz little Buzz\nFizz lamb, little Fizz\nBuzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";
            
            var result = FizzBuzzDetector.getOverlappings(input);
            
            Assert.Equal(expectedOutput, result.Answer);
            Assert.Equal(9, result.Overlappings);
        }

       

        [Fact]
        public void GetOverlappings_ShouldRemainUnchanged_ForNoAlphanumericWords()
        {
            string input = "!!! ??? ... ,,,";
          
            var result = FizzBuzzDetector.getOverlappings(input);
            Assert.Equal(input, result.Answer);
            Assert.Equal(0, result.Overlappings);
        }
         
       

        [Fact]
        public void GetOverlappings_ShouldPreservesPunctuationAndWhitespace_ForValidInput()
        {
            string input = "word1,   word2! word3 word4 word5 word6.";
            string expectedOutput = "word1,   word2! Fizz word4 Buzz Fizz";
            var result = FizzBuzzDetector.getOverlappings(input);
            Assert.Equal(expectedOutput, result.Answer);
            Assert.Equal(3, result.Overlappings);
        }
    }
}
