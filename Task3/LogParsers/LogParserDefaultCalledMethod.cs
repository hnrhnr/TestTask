using System.Globalization;
using Task3.Helpers;
using Task3.Objects;

namespace Task3.LogParsers
{
    public class LogParserDefaultCalledMethod : ILogParser
    {
        public bool TryParse(string logMessage, out LogRecord? log)
        {
            log = null;

            if (string.IsNullOrWhiteSpace(logMessage))
            {
                return false;
            }

            string[] logFields = logMessage.Split(' ',
                4,
                StringSplitOptions.RemoveEmptyEntries);

            if (logFields.Length != 4)
            {
                return false;
            }

            string inputDate = logFields[0];
            string inputTime = logFields[1];
            string inputLevel = logFields[2];
            string inputMessage = logFields[3];

            if (!DateTime.TryParseExact(
                inputDate,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return false;
            }

            if (!DateTime.TryParseExact(inputTime,
                "HH:mm:ss.fff",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
            {
                return false;
            }

            if (!LogLevelNormalizer.TryNormalize(inputLevel, out string normalizedLevel))
            {
                return false;
            }

            // Взят формат даты из шаблона выходного файла, не примера
            log = new LogRecord
            {
                Date = DateOnly.FromDateTime(date).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                Time = inputTime,
                Level = normalizedLevel,
                CalledMethod = "DEFAULT",
                Message = inputMessage
            };

            return true;
        }
    }
}
