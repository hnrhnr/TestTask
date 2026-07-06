using Task3.Helpers;

namespace Task3.Test
{
    public class LogLevelNormalizerTests
    {
        [Theory]
        [InlineData("Information", "INFO")]
        [InlineData("WARNING", "WARN")]
        [InlineData("ERROR", "ERROR")]
        [InlineData("Debug", "DEBUG")]
        [InlineData("INFO", "INFO")]
        [InlineData("WARN", "WARN")]
        public void LogLevelNormalizer_CorrectInput(string inputLevel, string expectedLevel) 
        { 
            bool result = LogLevelNormalizer.TryNormalize(inputLevel, out string normalizedLevel);

            Assert.True(result);
            Assert.Equal(expectedLevel, normalizedLevel);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Trace")]
        [InlineData("Message")]
        [InlineData("SOME")]
        public void LogLevelNormalizer_InvalidInput(string level)
        {
            bool result = LogLevelNormalizer.TryNormalize(level, out string normalizedLevel);

            Assert.False(result);
            Assert.Empty(normalizedLevel);
        }
    }
}
