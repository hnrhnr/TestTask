using Task3.LogParsers;
using Task3.Objects;

namespace Task3.Test
{
    public class LogParserTests
    {
        [Fact]
        public void LogParserDefaultCalledMethod_CorrectInput()
        {
            LogParserDefaultCalledMethod parser = new LogParserDefaultCalledMethod();

            string line =
                "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";

            bool result = parser.TryParse(line, out LogRecord? log);

            Assert.True(result);
            Assert.NotNull(log);

            Assert.Equal("10-03-2025", log!.Date);
            Assert.Equal("15:14:49.523", log.Time);
            Assert.Equal("INFO", log.Level);
            Assert.Equal("DEFAULT", log.CalledMethod);
            Assert.Equal("Версия программы: '3.4.0.48729'", log.Message);
        }

        [Fact]
        public void LogParserWithCalledMethod_CorrectInput()
        {
            LogParserWithCalledMethod parser = new LogParserWithCalledMethod();

            string line =
                "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";

            bool result = parser.TryParse(line, out LogRecord? log);

            Assert.True(result);
            Assert.NotNull(log);

            Assert.Equal("10-03-2025", log!.Date);
            Assert.Equal("15:14:51.5882", log.Time);
            Assert.Equal("INFO", log.Level);
            Assert.Equal("MobileComputer.GetDeviceId", log.CalledMethod);
            Assert.Equal("Код устройства: '@MINDEO-M40-D-410244015546'", log.Message);
        }

        [Theory]
        [InlineData("10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'")]
        [InlineData("2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'")]
        public void ComplexParser_BothTypesOfCorrectInput(string input)
        {
            ComplexLogParser parser = new();

            bool result = parser.TryParse(input, out LogRecord? log);

            Assert.True(result);
            Assert.NotNull(log);
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid input for test")]
        [InlineData("54.24.2025 77:14:49.523 WARNING Message")]
        [InlineData("10.03.2025 15:14:49.523 TRACE Message")]
        public void LogParserDefaultCalledMethod_InvalidInput(string input)
        {
            LogParserDefaultCalledMethod parser = new LogParserDefaultCalledMethod();

            bool result = parser.TryParse(input, out LogRecord? log);

            Assert.False(result);
            Assert.Null(log);
        }

        [Theory]
        [InlineData("")]
        [InlineData("test|of|method|with|inputs")]
        [InlineData("2025-03-10 15:14:51.5882|LEVEL|11|Method|Message")]
        [InlineData("2025-67-10 99:14:51.5882|INFO|11|Method|Message")]
        [InlineData("2025-03-10 15:14:51.5882|INFO|11")]
        public void LogParserWithCalledMethod_InvalidInput(string line)
        {
            LogParserWithCalledMethod parser = new LogParserWithCalledMethod();

            bool result = parser.TryParse(line, out LogRecord? log);

            Assert.False(result);
            Assert.Null(log);
        }

        [Fact]
        public void ComplexParser_InvalidInput()
        {
            ComplexLogParser parser = new();

            bool result = parser.TryParse(
                "aaa 23:42:64.196 invalid input",
                out LogRecord? log);

            Assert.False(result);
            Assert.Null(log);
        }
    }
}