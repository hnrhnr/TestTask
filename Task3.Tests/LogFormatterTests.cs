using Task3.Formatters;
using Task3.Objects;

namespace Task3.Test
{
    public class LogFormatterTests
    {
        [Fact]
        public void LogFormatterTest() 
        { 
            LogFormatter formatter = new LogFormatter();

            LogRecord record = new LogRecord()
            {
                Date = "10-03-2025",
                Time = "15:14:51.5882",
                Level = "WARN",
                CalledMethod = "MobileComputer.GetDeviceId",
                Message = "Message"
            };

            string result = formatter.Format(record);

            Assert.Equal(
                "10-03-2025\t15:14:51.5882\tWARN\tMobileComputer.GetDeviceId\tMessage",
                result);
        }
    }
}
