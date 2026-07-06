using Task3.Objects;

namespace Task3.LogParsers
{
    public class ComplexLogParser
    {
        private readonly List<ILogParser> _parsers;

        public ComplexLogParser()
        {
            _parsers = new List<ILogParser>
            {
                new LogParserDefaultCalledMethod(),
                new LogParserWithCalledMethod()
            };
        }

        public bool TryParse(string logMessage, out LogRecord? log)
        {
            foreach (ILogParser parser in _parsers)
            {
                if (parser.TryParse(logMessage, out log))
                {
                    return true;
                }
            }

            log = null;
            return false;
        }
    }
}
