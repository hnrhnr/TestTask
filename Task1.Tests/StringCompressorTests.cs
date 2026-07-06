namespace Task1.Tests
{
    public class StringCompressorTests
    {
        [Theory]
        [InlineData("a", "a")]
        [InlineData("aa", "a2")]
        [InlineData("abc", "abc")]
        [InlineData("aaab", "a3b")]
        [InlineData("abbb", "ab3")]
        [InlineData("aaabbcccdde", "a3b2c3d2e")]
        [InlineData("aabbaa", "a2b2a2")]
        public void TestCompress_ValidInput(string input, 
            string expectedOutput)
        {
            StringCompressor compressor = new();

            string actualOutput = compressor.Compress(input);

            Assert.Equal(expectedOutput, actualOutput);
        }

        [Theory]
        [InlineData("a", "a")]
        [InlineData("a2", "aa")]
        [InlineData("abc", "abc")]
        [InlineData("a3b", "aaab")]
        [InlineData("ab3", "abbb")]
        [InlineData("a3b2c3d2e", "aaabbcccdde")]
        [InlineData("a12", "aaaaaaaaaaaa")]
        public void TestDecompress_ValidInput(string input,
            string expectedOutput)
        {
            StringCompressor compressor = new();

            string actualOutput = compressor.Decompress(input);

            Assert.Equal(expectedOutput, actualOutput);
        }

        [Fact]
        public void TestCompress_NullInput()
        {
            StringCompressor compressor = new();

            Assert.Throws<ArgumentNullException>(
                () => compressor.Compress(null!));
        }

        [Fact]
        public void TestDecompress_NullInput()
        {
            StringCompressor compressor = new();

            Assert.Throws<ArgumentNullException>(
                () => compressor.Decompress(null!));
        }

        [Theory]
        [InlineData("A")]
        [InlineData("a1")]
        [InlineData("a-b")]
        [InlineData("a b")]
        [InlineData("рст")]
        [InlineData("")]
        public void TestCompress_InvalidInput(string input)
        {
            StringCompressor compressor = new();

            Assert.Throws<ArgumentException>(
                () => compressor.Compress(input));
        }

        [Theory]
        [InlineData("2a")]
        [InlineData("A2")]
        [InlineData("a-2")]
        [InlineData("a0")]
        [InlineData("a01")]
        [InlineData("a1")]
        [InlineData("")]
        public void TestDecompress_InvalidInput(string input)
        {
            StringCompressor compressor = new();

            Assert.Throws<ArgumentException>(
                () => compressor.Decompress(input));
        }
    }
}