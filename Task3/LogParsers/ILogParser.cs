using Task3.Objects;

namespace Task3.LogParsers
{
    public interface ILogParser
    {
        public bool TryParse(string logMessage, out LogRecord? log); 
    }
}
