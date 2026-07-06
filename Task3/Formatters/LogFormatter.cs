using Task3.Objects;

namespace Task3.Formatters
{
    public class LogFormatter
    {
        public string Format(LogRecord log)
        {
            return string.Join(
                "\t",
                log.Date,
                log.Time,
                log.Level,
                log.CalledMethod,
                log.Message);
        }
    }
}